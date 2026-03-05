using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalTask.BusinessLogic.DTOs.OrderDtos
{
    public class PlaceOrderDto
    {
        public int? CustomerId { get; set; }

        // Guest info — required when CustomerId is null
        public string GuestName { get; set; }
        public string GuestEmail { get; set; }
        public string GuestPhone { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Order must contain at least one item")]
        public List<BasketItemDto> Items { get; set; } = new List<BasketItemDto>();
    }
}
