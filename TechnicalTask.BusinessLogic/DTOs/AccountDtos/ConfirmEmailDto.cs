using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalTask.BusinessLogic.DTOs.AccountDtos
{
    public class ConfirmEmailDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public string Token { get; set; }
    }
}
