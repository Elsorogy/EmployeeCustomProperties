using Microsoft.EntityFrameworkCore;
using Pioneers.Core.Entities;

namespace Pioneers.Data
{
    public class EmployeeContext :DbContext
    {
        public EmployeeContext(DbContextOptions<EmployeeContext> options) :base(options)
        {
            
        }
        public DbSet<Employee> Employees {  get; set; }
        public DbSet<EmployeeProperty> EmployeeProperties { get; set; }
        public DbSet<EmployeePropertyOption> EmployeePropertiesOption { get; set; }
        public DbSet<EmployeePropertyValue> EmployeePropertyValues {  get; set; }
      
    }
}
