using System.Collections.Generic;
using PersonnelSystem.Models;

namespace PersonnelSystem.Services
{
    public interface IPersonnelManager
    {
        IList<Employee> GetAllEmployees();
        Employee GetEmployeeById(int id);
        void AddEmployee(Employee employee);
        void UpdateEmployee(int id, Employee employee);
        void DeleteEmployee(int id);
        void InitializeDemoEmployees(IList<Employee> demoEmployees);
    }
}
