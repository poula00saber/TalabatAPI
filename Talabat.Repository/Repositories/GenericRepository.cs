using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Models;
using Talabat.Core.Repositories;
using Talabat.Repository.Data;

namespace Talabat.Repository.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly StoreContext _dbContext;

        public GenericRepository(StoreContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<T>> GetAllAsync()

        {
            if (typeof(T) == typeof(Product)) { 
            
            return (IEnumerable<T>) await _dbContext.Products.Include(x=>x.ProductBrand).Include(x=>x.ProductType).ToListAsync();
            }


         return   await _dbContext.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        =>await _dbContext.Set<T>().FindAsync(id); // search locally first then in db

        //=> await _dbContext.Set<T>().Where(x => x.Id == id).FirstOrDefaultAsync();
    }
}
