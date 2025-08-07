using Pioneers.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.IRepositories
{
    public interface IEmployeeRepository :IRepository<Employee>
    {
        Task<List<Employee>> GetAllWithPropertiesAsync();
    }
}
