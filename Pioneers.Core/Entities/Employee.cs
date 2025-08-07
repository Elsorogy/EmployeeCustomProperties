using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.Entities
{
    public class Employee : BaseEntity
    {
        [Required]
        public String Name {  get; set; }
        [Required]
        public String Code { get; set; }
        public virtual ICollection<EmployeePropertyValue>? PropertyValues { get; set; }
    }
}
