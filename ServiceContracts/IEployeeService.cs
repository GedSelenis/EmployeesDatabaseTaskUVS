using ServiceContracts.DTO;

namespace ServiceContracts
{
    public interface IEployeeService
    {
        /// <summary>
        /// Gets a emplyee from the list of eployees.
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns>Requested employee response</returns>
        EmplyeeResponse? GetEmployee(int employeeId);

        /// <summary>
        /// adds a emplyee to the list of eployees.
        /// </summary>
        /// <param name="employeeAddRequest"></param>
        /// <returns>Returns true if it was added</returns>
        bool AddEmployee(EmployeeAddRequest employeeAddRequest);

        /// <summary>
        /// Sets a emplyee in the list of eployees.
        /// </summary>
        /// <param name="employeeSetRequest"></param>
        /// <returns>Returns true if it was added or modified</returns>
        bool SetEmployee(EmployeeSetRequest employeeSetRequest);

    }
}
