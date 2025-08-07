using Microsoft.EntityFrameworkCore;
using Pioneers.Core.Entities;
using Pioneers.Core.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly EmployeeContext context;
        protected DbSet<T> dbSet;
        public Repository(EmployeeContext context)
        {
            this.context = context;
            dbSet = context.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public IQueryable<T> GetAll()
        {
            return dbSet.AsQueryable();
        }       
    }
}
