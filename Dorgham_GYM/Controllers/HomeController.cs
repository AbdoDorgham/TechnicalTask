using Dorgham_GYM.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TechnicalTask.BusinessLogic.Interfaces.IServices;

namespace Dorgham_GYM.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;

        public HomeController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index()
        {
            var result = _productService.GetPagedProducts(1, 8);
            if (!result.IsFail)
            {
                ViewBag.Products = result.ReturnedObj;
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
