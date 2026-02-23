using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.Entities.Buiseness;

namespace TechnicalTask.BusinessLogic.Interfaces.IRepositories
{
    public interface ICustomerRepo : IBaseRepository<Customer>
    {
        IEnumerable<Customer> GetAllWithUser();
        Customer GetByIdWithUser(int id);
    }
}
