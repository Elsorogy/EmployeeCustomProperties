using Pioneers.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.IServices
{
    public interface IEmployeePropertyService
    {
        List<EmployeeProperty> GetAllAsync();
        Task AddAsync(EmployeeProperty property);
    }
}
