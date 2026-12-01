using System.Collections.Generic;
using PersonnelSystem.Models;

namespace PersonnelSystem.Services
{
    public interface IEmployeeValidator
    {
        IList<string> Validate(Employee employee);
    }
}
