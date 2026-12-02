using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.DashboardDtos;
using TechnicalTask.BusinessLogic.Utils;

namespace TechnicalTask.BusinessLogic.Interfaces.IServices
{
    public interface IAdminDashboardService
    {
        Result<DashboardStatsDto> GetDashboardStats();
        Result<PagedOrdersDto> GetPagedOrders(int page, int pageSize, string status = null, string type = null, string search = null);
        Result<AdminOrderDetailDto> GetOrderDetails(int orderId);
        Task<Result<string>> UpdateOrderStatus(int orderId, string status);
    }
}
