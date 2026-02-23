using Microsoft.EntityFrameworkCore;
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
    public class OrderRepo : BaseRepository<Order> , IOrderRepo
    {
        public OrderRepo(ApplicationDBContext context) : base(context) { }

        public IEnumerable<Order> GetAllDeleted() => _dbSet.Where(o => o.IsDeleted);

        public IEnumerable<Order> GetAllWithDetails()
        {
            return _dbSet.Where(o => !o.IsDeleted)
                         .Include(o => o.Customer)
                             .ThenInclude(c => c.User)
                         .Include(o => o.OrderItems)
                             .ThenInclude(oi => oi.Product)
                         .OrderByDescending(o => o.CreatedAt)
                         .ToList();
        }

        public Order GetByIdWithDetails(int id)
        {
            return _dbSet.Where(o => !o.IsDeleted && o.Id == id)
                         .Include(o => o.Customer)
                             .ThenInclude(c => c.User)
                         .Include(o => o.OrderItems)
                             .ThenInclude(oi => oi.Product)
                         .SingleOrDefault();
        }

    }
}
