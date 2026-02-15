using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    public class EmployeeSetRequest
    {
        public int EmployeeId { get; set; }
        public string EmplyeeName { get; set; }
        public int EployeeSalary { get; set; }
    }
}
