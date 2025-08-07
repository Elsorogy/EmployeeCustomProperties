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
    public class EmployeePropertyService : IEmployeePropertyService
    {
        private IRepository<EmployeeProperty> _repository;

        public EmployeePropertyService(IRepository<EmployeeProperty> repository)
        {
            _repository = repository;
        }
        public async Task AddAsync(EmployeeProperty property)
        {
            await _repository.AddAsync(property);
        }

        public  List<EmployeeProperty> GetAllAsync()
        {
            return  _repository.GetAll().ToList();
        }
    }
}
