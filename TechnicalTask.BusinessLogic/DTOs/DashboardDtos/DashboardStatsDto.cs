using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalTask.BusinessLogic.DTOs.DashboardDtos
{
    public class DashboardStatsDto
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ContactedOrders { get; set; }
        public int MemberOrders { get; set; }
        public int GuestOrders { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }
        public decimal TotalRevenue { get; set; }
        public int OrdersToday { get; set; }
        public List<AdminOrderSummaryDto> RecentOrders { get; set; } = new List<AdminOrderSummaryDto>();
    }
}
