using OriginalCrud.Interfaces;
using OriginalCrud.Models;

namespace OriginalCrud.Services
{
    public class EmployeeService : IEmployeeServices
    {
        private static List<Employee> employees = new List<Employee>
        {
            new Employee
            {
                Id = 1,
                Name = "Arun",
                Age = 25,
                Department = "IT",
                Salary = 35000,
                Email = "arun@gmail.com"

            },
            new Employee
            {
                Id = 2,
                Name = "Meera",
                Age = 27,
                Department = "HR",
                Salary = 40000,
                Email = "meera@gmail.com"
            }
        };
        public List<Employee> GetAllEmployees()
        {
            return employees;
        }
        public Employee? GetEmployeeById(int id)
        {
            return employees.FirstOrDefault(x => x.Id == id);
        }
        public Employee AddEmployee(Employee employee)
        {
            employee.Id = employees.Count== 0 ? 1 :employees.Max(e => e.Id)+ 1;
            employees.Add(employee);

            return employee;
            
        }
        public Employee? UpdateEmployee(int id, Employee employee)
        {
            var existingEmployee = employees.FirstOrDefault(r => r.Id == id);

            if(existingEmployee == null)
            {
                return null;

            }

            existingEmployee.Name = employee.Name;
            existingEmployee.Age = employee.Age;
            existingEmployee.Department = employee.Department;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.Email = employee.Email;

            return existingEmployee;

        }
        public Employee? PatchEmployee(int id, UpdateEmployeeDto employee)
        {
            var existingEmployee = employees.FirstOrDefault(e => e.Id == id);
            if(existingEmployee == null)
            {
                return null;
            }
            if(employee.Name != null) existingEmployee.Name = employee.Name;
            if (employee.Age != null) existingEmployee.Age = employee.Age.Value;
            if (employee.Department != null) existingEmployee.Department = employee.Department;
            if (employee.Salary != null) existingEmployee.Salary = employee.Salary.Value;
            if (employee.Email != null)existingEmployee.Email = employee.Email;

            return existingEmployee;
        }
        public bool DeleteEmployee(int id)
        {
            var existingEmployee = employees.FirstOrDefault(e => e.Id == id);

            if(existingEmployee == null)
            {
                return false;
            }
            employees.Remove(existingEmployee);
            return true;
        }
    }
}
