using Microsoft.AspNetCore.Mvc;
using TechnicalTask.BusinessLogic.Interfaces.IServices;

namespace Dorgham_GYM.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index(int page = 1, int pageSize = 12)
        {
            var result = _productService.GetPagedProducts(page, pageSize);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return View();
            }
            return View(result.ReturnedObj);
        }

        public IActionResult Details(int id)
        {
            var result = _productService.GetProductById(id);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Index));
            }
            return View(result.ReturnedObj);
        }
    }
}
