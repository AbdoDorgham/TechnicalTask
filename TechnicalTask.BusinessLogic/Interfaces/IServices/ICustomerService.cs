using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.CustomerDtos;
using TechnicalTask.BusinessLogic.DTOs.DashboardDtos;
using TechnicalTask.BusinessLogic.Utils;

namespace TechnicalTask.BusinessLogic.Interfaces.IServices
{
    public interface ICustomerService
    {
        public Result<DisplayCustomerDto> GetCustomerById(int id);
        public Result<IEnumerable<DisplayCustomerDto>> GetAllCustomers();
        public Result<PagedCustomersDto> GetPagedCustomers(int page, int pageSize, string filter = null, string search = null);
        public Result<DisplayCustomerDto> GetCustomerDetails(int id);
        public Task<Result<UpdateCustomerDto>> Update(UpdateCustomerDto customerDto);
        public Task<Result<string>> BanCustomer(int id, int hours);
        public Task<Result<string>> UnbanCustomer(int id);

    }
}
