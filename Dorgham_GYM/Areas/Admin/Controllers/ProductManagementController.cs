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

        public ProductManagementController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index(int page = 1)
        {
            var result = _productService.GetPagedProducts(page, 10);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return View();
            }
            return View(result.ReturnedObj);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await _productService.Add(dto);
            if (result.IsFail)
            {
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
        public async Task<IActionResult> Edit(UpdateProductDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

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
            var result = await _productService.Delete(id);
            if (result.IsFail)
                TempData["ErrorMessage"] = result.Message;
            else
                TempData["SuccessMessage"] = "Product deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
