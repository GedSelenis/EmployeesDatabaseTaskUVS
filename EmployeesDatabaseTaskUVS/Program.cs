using Services;

EmployeeService employeeService = new EmployeeService(new Data.AppDbContext(new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build()));

//Console.WriteLine(employeeService.GetEmployee(1));

List<string> arguments = args.ToList();

if (arguments.Count == 0)
{
    Console.WriteLine("No arguments provided.");
}
else
{
    string command = arguments[0].ToLower();
    switch (command)
    {
        case "set-employee":
            if (arguments.Count < 7)
            {
                Console.WriteLine("Insufficient arguments for 'set-employee' command. Usage: set-employee --employeeId id --employeeName name --employeeSalary salary");
            }
            else
            {
                int employeeId = 0;
                int employeeSalary = 0;
                string employeeName = String.Empty;
                bool idPresent = false, namePresent = false, salaryPresent = false;

                for (int i = 1; i < arguments.Count; i += 2)
                {
                    string option = arguments[i].ToLower();
                    if (i + 1 >= arguments.Count)
                    {
                        Console.WriteLine($"Missing value for option '{option}'.");
                        return;
                    }
                    string value = arguments[i + 1];
                    switch (option)
                    {
                        case "--employeeid":
                            if (!int.TryParse(value, out employeeId))
                            {
                                Console.WriteLine("Invalid EmployeeId. It should be an integer.");
                                return;
                            }
                            idPresent = true;
                            break;
                        case "--employeename":
                            employeeName = value;
                            namePresent = true;
                            break;
                        case "--employeesalary":
                            if (!int.TryParse(value, out employeeSalary))
                            {
                                Console.WriteLine("Invalid EmployeeSalary. It should be an integer.");
                                return;
                            }
                            salaryPresent = true;
                            break;
                        default:
                            Console.WriteLine($"Unknown option '{option}'.");
                            return;
                    }
                }

                if (!idPresent || !namePresent || !salaryPresent)
                {
                    Console.WriteLine("Missing required options. Usage: set-employee --employeeId id --employeeName name --employeeSalary salary");
                    return;
                }

                var addRequest = new ServiceContracts.DTO.EmployeeSetRequest
                {
                    EmployeeId = employeeId,
                    EmplyeeName = employeeName,
                    EployeeSalary = employeeSalary
                };
                bool isAdded = employeeService.SetEmployee(addRequest);
                Console.WriteLine(isAdded ? "Employee set successfully." : "Failed to set employee.");
            }
            break;
        case "add-employee":
            if (arguments.Count < 7)
            {
                Console.WriteLine("Insufficient arguments for 'add-employee' command. Usage: add-employee --employeeId id --employeeName name --employeeSalary salary");
            }
            else
            {
                int employeeId = 0;
                int employeeSalary = 0;
                string employeeName = String.Empty;
                bool idPresent = false, namePresent = false, salaryPresent = false;

                for (int i = 1; i < arguments.Count; i += 2)
                {
                    string option = arguments[i].ToLower();
                    if (i + 1 >= arguments.Count)
                    {
                        Console.WriteLine($"Missing value for option '{option}'.");
                        return;
                    }
                    string value = arguments[i + 1];
                    switch (option)
                    {
                        case "--employeeid":
                            if (!int.TryParse(value, out employeeId))
                            {
                                Console.WriteLine("Invalid EmployeeId. It should be an integer.");
                                return;
                            }
                            idPresent = true;
                            break;
                        case "--employeename":
                            employeeName = value;
                            namePresent = true;
                            break;
                        case "--employeesalary":
                            if (!int.TryParse(value, out employeeSalary))
                            {
                                Console.WriteLine("Invalid EmployeeSalary. It should be an integer.");
                                return;
                            }
                            salaryPresent = true;
                            break;
                        default:
                            Console.WriteLine($"Unknown option '{option}'.");
                            return;
                    }
                }

                if (!idPresent || !namePresent || !salaryPresent)
                {
                    Console.WriteLine("Missing required options. Usage: add-employee --employeeId id --employeeName name --employeeSalary salary");
                    return;
                }

                var addRequest = new ServiceContracts.DTO.EmployeeAddRequest
                {
                    EmployeeId = employeeId,
                    EmplyeeName = employeeName,
                    EployeeSalary = employeeSalary
                };
                bool isAdded = employeeService.AddEmployee(addRequest);
                Console.WriteLine(isAdded ? "Employee added successfully." : "Failed to add employee. Employee may already exist.");
            }
            break;
        case "get-employee":
            if (arguments.Count < 3)
            {
                Console.WriteLine("Insufficient arguments for 'get-employee' command. Usage: get-employee --employeeId id");
            }
            else
            {
                int employeeId = 0;
                bool idPresent = false;
                for (int i = 1; i < arguments.Count; i += 2)
                {
                    string option = arguments[i].ToLower();
                    if (i + 1 >= arguments.Count)
                    {
                        Console.WriteLine($"Missing value for option '{option}'.");
                        return;
                    }
                    string value = arguments[i + 1];
                    if (option == "--employeeid")
                    {
                        if (!int.TryParse(value, out employeeId))
                        {
                            Console.WriteLine("Invalid EmployeeId. It should be an integer.");
                            return;
                        }
                        idPresent = true;
                    }
                    else
                    {
                        Console.WriteLine($"Unknown option '{option}'.");
                        return;
                    }
                }

                var employee = employeeService.GetEmployee(employeeId);
                if (employee != null)
                {
                    Console.WriteLine($"Employee ID: {employee.EmployeeId}, Name: {employee.EmplyeeName}, Salary: {employee.EployeeSalary}");
                }
                else
                {
                    Console.WriteLine("Employee not found.");
                }
            }
            break;
        default:
            Console.WriteLine("Unknown command. Available commands: add, get");
            break;
    }
}
