using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalTask.BusinessLogic.DTOs.ProductDtos;
using TechnicalTask.BusinessLogic.Interfaces.IServices;

namespace Dorgham_GYM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductManagementController : Controller
    {
        private readonly IProductService _productService;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private const string _imageFolder = "Images/products";
        private const string _tempFolder = "Images/temp";

        public ProductManagementController(IProductService productService, IWebHostEnvironment env)
        {
            _productService = productService;
            _env = env;
        }

        public IActionResult Index(int page = 1, string search = null)
        {
            var result = _productService.GetPagedProducts(page, 8, search);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return View();
            }
            ViewBag.CurrentSearch = search;
            return View(result.ReturnedObj);
        }

        public IActionResult Create()
        {
            return View();
        }

        // Called via AJAX when user selects a file — saves to temp folder immediately
        [HttpPost]
        public async Task<IActionResult> UploadTemp(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return BadRequest(new { error = "No file received." });

            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(ext))
                return BadRequest(new { error = $"Invalid file type. Allowed: {string.Join(", ", _allowedExtensions)}" });

            const long maxSize = 5 * 1024 * 1024;
            if (imageFile.Length > maxSize)
                return BadRequest(new { error = "Image must not exceed 5 MB." });

            // Clean up temp files older than 1 hour on each upload
            CleanupTempFolder();

            var fileName = $"tmp_{Guid.NewGuid()}{ext}";
            var folderPath = Path.Combine(_env.WebRootPath, _tempFolder);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(fullPath, FileMode.Create))
                await imageFile.CopyToAsync(stream);

            return Ok(new { tempPath = $"/{_tempFolder}/{fileName}" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductDto dto, string tempImagePath)
        {
            ModelState.Remove(nameof(dto.ImageUrl));

            if (string.IsNullOrEmpty(tempImagePath))
                ModelState.AddModelError("imageFile", "Product image is required.");

            if (!ModelState.IsValid)
            {
                ViewBag.TempImagePath = tempImagePath;
                return View(dto);
            }

            // Move temp image to permanent location
            var moveResult = MoveTempToPermanent(tempImagePath);
            if (moveResult.Error != null)
            {
                ViewBag.TempImagePath = tempImagePath;
                ModelState.AddModelError("imageFile", moveResult.Error);
                return View(dto);
            }
            dto.ImageUrl = moveResult.RelativePath;

            var result = await _productService.Add(dto);
            if (result.IsFail)
            {
                DeleteImageFile(dto.ImageUrl);
                TempData["ErrorMessage"] = result.Message;
                return View(dto);
            }

            TempData["SuccessMessage"] = "Product created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var result = _productService.GetProductById(id);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            var product = result.ReturnedObj;
            var dto = new UpdateProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl
            };
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProductDto dto, string tempImagePath)
        {
            ModelState.Remove(nameof(dto.ImageUrl));

            if (!ModelState.IsValid)
            {
                ViewBag.TempImagePath = tempImagePath;
                return View(dto);
            }

            if (!string.IsNullOrEmpty(tempImagePath))
            {
                // New image was selected — delete old, promote temp to permanent
                DeleteImageFile(dto.ImageUrl);

                var moveResult = MoveTempToPermanent(tempImagePath);
                if (moveResult.Error != null)
                {
                    ViewBag.TempImagePath = tempImagePath;
                    ModelState.AddModelError("imageFile", moveResult.Error);
                    return View(dto);
                }
                dto.ImageUrl = moveResult.RelativePath;
            }

            var result = await _productService.Update(dto);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return View(dto);
            }

            TempData["SuccessMessage"] = "Product updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var productResult = _productService.GetProductById(id);
            if (!productResult.IsFail)
                DeleteImageFile(productResult.ReturnedObj.ImageUrl);

            var result = await _productService.Delete(id);
            if (result.IsFail)
                TempData["ErrorMessage"] = result.Message;
            else
                TempData["SuccessMessage"] = "Product deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // --------------------------------------------------------
        // Private helpers
        // --------------------------------------------------------

        private (string RelativePath, string Error) MoveTempToPermanent(string tempRelativePath)
        {
            if (string.IsNullOrEmpty(tempRelativePath) || !tempRelativePath.StartsWith($"/{_tempFolder}/"))
                return (null, "Invalid temporary image path.");

            var tempFull = Path.Combine(_env.WebRootPath, tempRelativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (!System.IO.File.Exists(tempFull))
                return (null, "Temporary image not found. Please re-upload the image.");

            var ext = Path.GetExtension(tempFull);
            var finalName = $"product_{Guid.NewGuid()}{ext}";
            var finalFolder = Path.Combine(_env.WebRootPath, _imageFolder);
            if (!Directory.Exists(finalFolder))
                Directory.CreateDirectory(finalFolder);

            var finalFull = Path.Combine(finalFolder, finalName);
            System.IO.File.Move(tempFull, finalFull);

            return ($"/{_imageFolder}/{finalName}", null);
        }

        private void DeleteImageFile(string relativeUrl)
        {
            if (string.IsNullOrEmpty(relativeUrl) || !relativeUrl.StartsWith($"/{_imageFolder}/"))
                return;

            var fullPath = Path.Combine(_env.WebRootPath, relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        private void CleanupTempFolder()
        {
            var folder = Path.Combine(_env.WebRootPath, _tempFolder);
            if (!Directory.Exists(folder)) return;

        }
    }
}

