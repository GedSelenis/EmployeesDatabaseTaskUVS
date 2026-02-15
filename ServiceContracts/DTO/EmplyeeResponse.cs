using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    public class EmplyeeResponse
    {
        public int EmployeeId { get; set; }
        public string EmplyeeName { get; set; }
        public int EployeeSalary { get; set; }

        override public string ToString()
        {
            return $"EmployeeId: {EmployeeId}, EmplyeeName: {EmplyeeName}, EployeeSalary: {EployeeSalary}";
        }
    }

    public static class EmplyeeExtension
    {
        public static EmplyeeResponse ToEmplyeeResponse(this Employee employee)
        {
            return new EmplyeeResponse()
            {
                EmployeeId = employee.employeeid,
                EmplyeeName = employee.employeename,
                EployeeSalary = employee.employeesalary
            };
        }
    }
}
