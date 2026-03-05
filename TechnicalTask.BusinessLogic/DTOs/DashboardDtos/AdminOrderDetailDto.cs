using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.OrderDtos;

namespace TechnicalTask.BusinessLogic.DTOs.DashboardDtos
{
    public class AdminOrderDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public decimal Price { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public string Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool IsGuest { get; set; }

        // Customer / guest info
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }

        // Order items
        public List<AdminOrderItemDto> Items { get; set; } = new List<AdminOrderItemDto>();
    }
}
