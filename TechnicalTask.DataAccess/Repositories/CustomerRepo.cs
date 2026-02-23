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
    public class CustomerRepo : BaseRepository<Customer> , ICustomerRepo
    {
        public CustomerRepo(ApplicationDBContext context) : base(context){ }

        public IEnumerable<Customer> GetAllWithUser()
        {
            return _dbSet.Where(c => !c.IsDeleted)
                         .Include(c => c.User)
                         .Include(c => c.Orders)
                         .OrderByDescending(c => c.CreatedAt)
                         .ToList();
        }

        public Customer GetByIdWithUser(int id)
        {
            return _dbSet.Where(c => !c.IsDeleted && c.Id == id)
                         .Include(c => c.User)
                         .Include(c => c.Orders.Where(o => !o.IsDeleted))
                         .SingleOrDefault();
        }
    }
}
