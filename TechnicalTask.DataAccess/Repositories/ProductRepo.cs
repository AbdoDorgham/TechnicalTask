using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.Entities.Buiseness;
using TechnicalTask.BusinessLogic.Interfaces.IRepositories;
using TechnicalTask.DataAccess.Data;

namespace TechnicalTask.DataAccess.Repositories
{
    public class ProductRepo : BaseRepository<Product>, IProductRepo
    {
        public ProductRepo(ApplicationDBContext context) : base(context) { }

        public IEnumerable<Product> GetPagedProducts(int page, int pageSize)
        {
            return _dbSet.Where(p => !p.IsDeleted)
                         .OrderByDescending(p => p.CreatedAt)
                         .Skip((page - 1) * pageSize)
                         .Take(pageSize)
                         .ToList();
        }

        public int GetTotalCount()
        {
            return _dbSet.Count(p => !p.IsDeleted);
        }
    }
}
