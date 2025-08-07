using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.Entities
{
    public class EmployeePropertyValue : BaseEntity
    {
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }

        public virtual Employee? Employee { get; set; }
        [ForeignKey("EmployeeProperty")]
        public int EmployeePropertyId { get; set; }

        public virtual EmployeeProperty? EmployeeProperty { get; set; }

        public string? Value { get; set; }
    }
}
