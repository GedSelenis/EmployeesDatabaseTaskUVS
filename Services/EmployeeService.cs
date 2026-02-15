using Data;
using Entities;
using ServiceContracts;
using ServiceContracts.DTO;

namespace Services
{
    public class EmployeeService : IEployeeService
    {
        readonly AppDbContext _appDbContext;

        public EmployeeService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public bool AddEmployee(EmployeeAddRequest employeeAddRequest)
        {
            Employee employee = new Employee()
            {
                employeeid = employeeAddRequest.EmployeeId,
                employeename = employeeAddRequest.EmplyeeName,
                employeesalary = employeeAddRequest.EployeeSalary
            };
            if (employee == null || _appDbContext.employees.Where(e => e.employeeid == employeeAddRequest.EmployeeId).FirstOrDefault() != null)
                return false;
            _appDbContext.employees.Add(employee);
            _appDbContext.SaveChanges();
            return true;
        }

        public EmplyeeResponse? GetEmployee(int employeeId)
        {
            Employee? employee = _appDbContext.employees.Where(e => e.employeeid == employeeId).FirstOrDefault();
            return employee?.ToEmplyeeResponse() ?? null;
        }

        public bool SetEmployee(EmployeeSetRequest employeeSetRequest)
        {
            Employee employee = new Employee()
            {
                employeeid = employeeSetRequest.EmployeeId,
                employeename = employeeSetRequest.EmplyeeName,
                employeesalary = employeeSetRequest.EployeeSalary
            };
            if (employee == null)
                return false;
            else if (_appDbContext.employees.Where(e => e.employeeid == employeeSetRequest.EmployeeId).FirstOrDefault() != null)
            {
                _appDbContext.employees.Where(e => e.employeeid == employeeSetRequest.EmployeeId).FirstOrDefault().employeename = employeeSetRequest.EmplyeeName;
                _appDbContext.employees.Where(e => e.employeeid == employeeSetRequest.EmployeeId).FirstOrDefault().employeesalary = employeeSetRequest.EployeeSalary;
                _appDbContext.SaveChanges();
                return true;
            }
            _appDbContext.employees.Add(employee);
            _appDbContext.SaveChanges();
            return true;
        }
    }
}
