using Pioneers.Core.Entities;
using Pioneers.Core.IRepositories;
using Pioneers.Core.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task AddAsync(Employee employee)
        {
           await _employeeRepository.AddAsync(employee);
        }

       

        public async Task<List<Employee>> GetAllWithPropertiesAsync()
        {
            return await _employeeRepository.GetAllWithPropertiesAsync();
        }
    }
}
