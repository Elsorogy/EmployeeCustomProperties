using Pioneers.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.IServices
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllWithPropertiesAsync();
        Task AddAsync(Employee employee);
    }
}
