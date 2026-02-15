using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Employee
    {
        [Key]
        [Required]
        public int employeeid { get; set; }
        [Required]
        public string employeename { get; set; }
        [Required]
        public int employeesalary { get; set; }
    }
}
