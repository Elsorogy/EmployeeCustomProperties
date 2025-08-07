using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pioneers.Core.Entities;
using Pioneers.Core.IServices;

namespace Pioneers.Controllers
{
    public class EmployeePropertyController : Controller
    {
        private IEmployeePropertyService _employeePropertyService;
        

        public EmployeePropertyController(IEmployeePropertyService employeePropertyService )
        {
            _employeePropertyService = employeePropertyService;
            
        }
        public  IActionResult Index()
        {
            var prop =  _employeePropertyService.GetAllAsync();
            return View(prop);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.PropertyTypes = new SelectList(Enum.GetValues(typeof(PropertyType)));
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeProperty employeeProperty, List<string>? optionValues)
        {
            if (ModelState.IsValid)
            {
                if (employeeProperty.Type == PropertyType.Dropdown && optionValues != null)
                {
                    employeeProperty.Options = optionValues
                        .Where(v => !string.IsNullOrWhiteSpace(v))
                        .Select(v => new EmployeePropertyOption { Value = v })
                        .ToList();
                }

                await _employeePropertyService.AddAsync(employeeProperty);
                return RedirectToAction("Index"); 
            }

            ViewBag.PropertyTypes = new SelectList(Enum.GetValues(typeof(PropertyType)));
            return View(employeeProperty);
        }
    }
}
