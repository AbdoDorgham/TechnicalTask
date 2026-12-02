using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalTask.BusinessLogic.Interfaces.IServices;

namespace Dorgham_GYM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CustomerManagementController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerManagementController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public IActionResult Index(string filter = null, int page = 1, string search = null)
        {
            ViewBag.CurrentFilter = filter;
            ViewBag.CurrentSearch = search;

            var result = _customerService.GetPagedCustomers(page, 8, filter, search);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return View();
            }

            return View(result.ReturnedObj);
        }

        public IActionResult Details(int id)
        {
            var result = _customerService.GetCustomerDetails(id);
            if (result.IsFail)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Index));
            }
            return View(result.ReturnedObj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ban(int id, int hours = 6)
        {
            var result = await _customerService.BanCustomer(id, hours);
            if (result.IsFail)
                TempData["ErrorMessage"] = result.Message;
            else
                TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unban(int id)
        {
            var result = await _customerService.UnbanCustomer(id);
            if (result.IsFail)
                TempData["ErrorMessage"] = result.Message;
            else
                TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
