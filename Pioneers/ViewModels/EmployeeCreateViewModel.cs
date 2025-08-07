using System.ComponentModel.DataAnnotations;

namespace Pioneers.ViewModels
{
    public class EmployeeCreateViewModel
    {
        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        public List<EmployeePropertyValueViewModel> Properties { get; set; } = new List<EmployeePropertyValueViewModel>();
    }
}
