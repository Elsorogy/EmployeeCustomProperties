using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.Entities
{
    public enum PropertyType
    {
        String,
        Integer,
        Date,
        Dropdown
    }
    public class EmployeeProperty :BaseEntity
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public PropertyType Type { get; set; }

        public bool IsRequired { get; set; }

        public virtual ICollection<EmployeePropertyOption>? Options { get; set; }
    }
}
