using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.Entities.Buiseness;

namespace TechnicalTask.BusinessLogic.Interfaces.IRepositories
{
    public interface IProductRepo : IBaseRepository<Product>
    {
        IEnumerable<Product> GetPagedProducts(int page, int pageSize);
        int GetTotalCount();
    }
}
