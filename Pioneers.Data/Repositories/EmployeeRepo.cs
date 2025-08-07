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
    public class EmployeeRepo : Repository<Employee>, IEmployeeRepository
    {
        private readonly EmployeeContext context;

        public EmployeeRepo(EmployeeContext context) : base(context) {
            this.context = context;
        }
        public async Task<List<Employee>> GetAllWithPropertiesAsync()
        {
            return await context.Employees
          .Include(e => e.PropertyValues)
          .ThenInclude(ep => ep.EmployeeProperty)
          .ToListAsync();
        }
    }
}
