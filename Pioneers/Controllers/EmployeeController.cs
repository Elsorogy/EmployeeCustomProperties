using Microsoft.AspNetCore.Mvc;
using Pioneers.Core.Entities;
using Pioneers.Core.IServices;
using Pioneers.ViewModels;
using System.Threading.Tasks;

namespace Pioneers.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeePropertyService _propertyService;

        public EmployeeController(
            IEmployeeService employeeService,
            IEmployeePropertyService propertyDefinitionService)
        {
            _employeeService = employeeService;
            _propertyService = propertyDefinitionService;
        }
        public async Task<IActionResult> Index()
        {
            var emps = await _employeeService.GetAllWithPropertiesAsync();
            var empWithProp = emps.Select(e => new DisplayEmployeeViewModel
            {
                Id = e.Id,
                Code = e.Code,
                Name = e.Name,
                Properties = e.PropertyValues.ToDictionary(
                 pv => pv.EmployeeProperty.Name,
                 pv => pv.EmployeeProperty.Type == PropertyType.Dropdown
                ? pv.EmployeeProperty.Options?.FirstOrDefault(o => o.Value == pv.Value)?.Value ?? "N/A"
                : pv.Value)}).ToList();
            return View(empWithProp);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var properties =  _propertyService.GetAllAsync();

            var model = new EmployeeCreateViewModel
            {
                Properties = properties.Select(p => new EmployeePropertyValueViewModel
                {
                    PropertyId = p.Id,
                    Name = p.Name,
                    Type = p.Type,
                    Options = p.Type == PropertyType.Dropdown ? p.Options.ToList() : null
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(EmployeeCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var properties = _propertyService.GetAllAsync();

                model.Properties = properties.Select(p => new EmployeePropertyValueViewModel
                {
                    PropertyId = p.Id,
                    Name = p.Name,
                    Type = p.Type,
                    Options = p.Type == PropertyType.Dropdown ? p.Options.ToList() : null
                }).ToList();

                return View(model);
            }

            var employee = new Employee
            {
                Code = model.Code,
                Name = model.Name,
                PropertyValues = model.Properties.Select(p => new EmployeePropertyValue
                {
                    EmployeePropertyId = p.PropertyId,
                    Value = p.Value
                }).ToList()
            };

            await _employeeService.AddAsync(employee);
            return RedirectToAction("Index");
        }
    }
}
