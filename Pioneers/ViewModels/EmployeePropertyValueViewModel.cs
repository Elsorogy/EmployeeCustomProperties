using Pioneers.Core.Entities;

namespace Pioneers.ViewModels
{
    public class EmployeePropertyValueViewModel
    {
        public int PropertyId { get; set; }

        public string Name { get; set; }

        public PropertyType Type { get; set; }

        public string? Value { get; set; }

        public List<EmployeePropertyOption>? Options { get; set; }
    }
}
