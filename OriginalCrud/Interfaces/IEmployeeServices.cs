using OriginalCrud.Models;

namespace OriginalCrud.Interfaces
{
    public interface IEmployeeServices
    {
        List<Employee> GetAllEmployees();
        Employee? GetEmployeeById(int id);

        Employee AddEmployee(Employee employee);

        Employee? UpdateEmployee(int id, Employee employee);
        Employee? PatchEmployee(int id, UpdateEmployeeDto employee);
        bool DeleteEmployee(int id);
    }

}
