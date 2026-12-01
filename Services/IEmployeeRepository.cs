using System.Collections.Generic;
using PersonnelSystem.Models;

namespace PersonnelSystem.Services
{
    public interface IEmployeeRepository
    {
        IList<Employee> GetAll();
        Employee GetById(int id);
        bool HasEmployeeFiles();
        string SeedVersion { get; }
        void SetSeedVersion(string version);
        bool SeedIfEmpty(IList<Employee> employees);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}
