using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalTask.BusinessLogic.Interfaces.IServices;

namespace Dorgham_GYM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderManagementController : Controller
    {
        private readonly IAdminDashboardService _dashboardService;

        public OrderManagementController(IAdminDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public IActionResult Index(string status = null)
        {
            ViewBag.CurrentStatus = status;

            var result = string.IsNullOrEmpty(status)
                ? _dashboardService.GetAllOrders()
                : _dashboardService.GetOrdersByStatus(status);

            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return View(Enumerable.Empty<TechnicalTask.BusinessLogic.DTOs.DashboardDtos.AdminOrderSummaryDto>());
            }

            return View(result.ReturnedObj);
        }

        public IActionResult Details(int id)
        {
            var result = _dashboardService.GetOrderDetails(id);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Index));
            }
            return View(result.ReturnedObj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkContacted(int id)
        {
            var result = await _dashboardService.UpdateOrderStatus(id, "Contacted");
            if (result.IsFail)
                TempData["ErrorMessage"] = result.Message;
            else
                TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
