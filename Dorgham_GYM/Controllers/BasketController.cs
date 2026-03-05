using Dorgham_GYM.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechnicalTask.BusinessLogic.DTOs.OrderDtos;
using TechnicalTask.BusinessLogic.Interfaces.IServices;

namespace Dorgham_GYM.Controllers
{
    public class BasketController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;

        public BasketController(IOrderService orderService, IProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
        }

        public IActionResult Index()
        {
            ViewBag.IsLoggedIn = User.Identity?.IsAuthenticated == true;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto placeOrderDto)
        {
            if (placeOrderDto == null || placeOrderDto.Items == null || !placeOrderDto.Items.Any())
                return BadRequest(new { isFail = true, message = "Basket is empty" });

            bool isLoggedIn = User.Identity?.IsAuthenticated == true;

            if (isLoggedIn)
            {
                int? userId = null;
                var claimValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(claimValue) && int.TryParse(claimValue, out int claimUserId))
                    userId = claimUserId;
                userId ??= HttpContext.Session.GetUserId();

                if (userId == null)
                    return Unauthorized(new { isFail = true, message = "Please login first" });

                placeOrderDto.CustomerId = userId.Value;
            }
            else
            {
                placeOrderDto.CustomerId = null;
            }

            // Validate each item's price against the database
            foreach (var item in placeOrderDto.Items)
            {
                var productResult = _productService.GetProductById(item.ProductId);
                if (productResult.IsFail)
                    return BadRequest(new { isFail = true, message = $"Product not found: {item.ProductName}" });

                item.UnitPrice = productResult.ReturnedObj.Price;
            }

            var result = await _orderService.PlaceOrder(placeOrderDto);

            if (result.IsFail)
                return BadRequest(new { isFail = true, message = result.Message });

            return Ok(new {
                isFail = false,
                message = result.Message,
                orderId = result.ReturnedObj?.Id,
                discount = isLoggedIn ? 2m : 0m
            });
        }

        public IActionResult Confirmation(int orderId)
        {
            var result = _orderService.GetById(orderId);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction("Index", "Home");
            }
            ViewBag.OrderId = orderId;
            return View();
        }
    }
}
