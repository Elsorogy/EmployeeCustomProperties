using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.Entities
{
    public class EmployeePropertyOption :BaseEntity  //for dropdown list  values
    {
        public string Value { get; set; }
        [ForeignKey("EmployeeProperty")]
        public int EmployeePropertyId { get; set; }

        public virtual EmployeeProperty? EmployeeProperty { get; set; }
    }
}
