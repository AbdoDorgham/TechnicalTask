using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.Entities.General;

namespace TechnicalTask.BusinessLogic.Entities.Buiseness
{
    public class Order : BaseEntity
    {

        public string Title { get; set; }
        public string Details { get; set; }
        public decimal Price { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal DiscountPercent { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        // Guest info (populated when CustomerId is null)
        [MaxLength(200)]
        public string GuestName { get; set; }

        [MaxLength(200)]
        public string GuestEmail { get; set; }

        [MaxLength(50)]
        public string GuestPhone { get; set; }

        [ForeignKey(nameof(Customer))]
        public int? CustomerId { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }

    }
}
