using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using PersonnelSystem.Models;
using PersonnelSystem.Services;

namespace PersonnelSystem.Managers
{
    public class PersonnelManager : IPersonnelManager
    {
        private readonly IEmployeeRepository repository;
        private readonly IEmployeeValidator validator;

        public PersonnelManager() : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Employees"), new EmployeeValidator()) { }
        public PersonnelManager(string folder) : this(folder, new EmployeeValidator()) { }
        private PersonnelManager(string folder, IEmployeeValidator validator)
            : this(new JsonEmployeeRepository(folder, validator), validator) { }
        public PersonnelManager(IEmployeeRepository repository, IEmployeeValidator validator)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            if (validator == null) throw new ArgumentNullException("validator");
            this.repository = repository;
            this.validator = validator;
        }

        public IList<Employee> GetAllEmployees()
        {
            return repository.GetAll().Where(IsValid).ToList();
        }

        public Employee GetEmployeeById(int id)
        {
            Employee employee = repository.GetById(id);
            return IsValid(employee) ? employee : null;
        }

        private bool IsValid(Employee employee)
        {
            if (employee == null) return false;
            IList<string> errors = validator.Validate(employee);
            return errors != null && errors.Count == 0;
        }

        public void AddEmployee(Employee employee)
        {
            Normalize(employee);
            ValidateOrThrow(employee);
            repository.Add(employee);
        }

        public void UpdateEmployee(int id, Employee employee)
        {
            if (employee == null) throw new ArgumentNullException("employee");
            if (id <= 0 || GetEmployeeById(id) == null) throw new KeyNotFoundException("Сотрудник не найден.");
            employee.Id = id;
            Normalize(employee);
            ValidateOrThrow(employee);
            repository.Update(employee);
        }

        public void SaveEmployee(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException("employee");
            UpdateEmployee(employee.Id, employee);
        }

        public void DeleteEmployee(int id)
        {
            if (id <= 0 || GetEmployeeById(id) == null) throw new KeyNotFoundException("Сотрудник не найден.");
            repository.Delete(id);
        }

        public void InitializeDemoEmployees(IList<Employee> demoEmployees)
        {
            if (demoEmployees == null) throw new ArgumentNullException("demoEmployees");
            string version = repository.SeedVersion;
            if (version == "demo employees created" && TryUpgradeLegacyDemoSet(demoEmployees)) return;
            if (repository.HasEmployeeFiles())
            {
                if (string.IsNullOrEmpty(version)) repository.SetSeedVersion("existing-data-v2");
                return;
            }
            if (!string.IsNullOrEmpty(version)) return;
            foreach (Employee employee in demoEmployees)
            {
                Normalize(employee);
                ValidateOrThrow(employee);
            }
            repository.SeedIfEmpty(demoEmployees);
        }

        private bool TryUpgradeLegacyDemoSet(IList<Employee> demos)
        {
            IList<Employee> current = repository.GetAll();
            string[] oldNames = { "Иванов Алексей Сергеевич", "Петрова Мария Андреевна", "Смирнов Дмитрий Олегович", "Кузнецова Анна Викторовна", "Соколов Максим Игоревич" };
            if (current.Count != oldNames.Length || demos.Count != 12) return false;
            foreach (string name in oldNames)
            {
                Employee employee = current.FirstOrDefault(x => x.FullName == name);
                Employee sample = demos.First(x => x.FullName == name);
                if (employee == null || employee.Id != Array.IndexOf(oldNames, name) + 1 || employee.Department != sample.Department || employee.Position != sample.Position ||
                    employee.Gender != sample.Gender || employee.BirthDate.Year != sample.BirthDate.Year || employee.WorkStartDate.Year != sample.WorkStartDate.Year ||
                    employee.Phone != sample.Phone || employee.BirthPlace != "г. Новосибирск" || employee.PhotoPath != "" ||
                    employee.PreviousWorks.Count != 0 || employee.PositionChanges.Count != 0 || employee.Rewards.Count != 0 || employee.DisciplinaryActions.Count != 0 ||
                    employee.Address != "г. Новосибирск, ул. Учебная, д. 10" || employee.Email != null && employee.Email.Length > 0 ||
                    employee.Institution != "Новосибирский государственный университет" || employee.EducationLevel != "Высшее" || employee.Specialty != sample.Specialty ||
                    employee.Degree != "Не имеется" || employee.AcademicTitle != "Не имеется" ||
                    employee.EducationDocument != "Диплом о высшем образовании (тестовые данные)" || employee.PassportIssuedBy != "Тестовые данные" || employee.PassportNumber != "0000 000000")
                    return false;
            }

            int index = 0;
            foreach (string name in oldNames)
            {
                Employee oldEmployee = current.First(x => x.FullName == name);
                Employee newDemo = demos.First(x => x.FullName == name);
                oldEmployee.Email = newDemo.Email;
                DemoDataFactory.ApplyHistory(oldEmployee, index++);
                UpdateEmployee(oldEmployee.Id, oldEmployee);
            }
            foreach (Employee demo in demos.Where(x => !oldNames.Contains(x.FullName))) AddEmployee(demo);
            repository.SetSeedVersion("demo-v2");
            return true;
        }

        private void ValidateOrThrow(Employee employee)
        {
            IList<string> errors = validator.Validate(employee);
            if (errors.Count > 0) throw new ArgumentException(string.Join(Environment.NewLine, errors));
        }

        private static void Normalize(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException("employee");
            employee.FullName = Regex.Replace((employee.FullName ?? "").Trim(), @"\s+", " ");
            employee.Gender = Clean(employee.Gender); employee.Email = Clean(employee.Email);
            employee.BirthPlace = Clean(employee.BirthPlace); employee.Address = Clean(employee.Address); employee.Phone = Clean(employee.Phone);
            employee.EducationLevel = Clean(employee.EducationLevel); employee.Institution = Clean(employee.Institution);
            employee.Specialty = Clean(employee.Specialty); employee.EducationDocument = Clean(employee.EducationDocument);
            employee.Degree = Clean(employee.Degree); employee.AcademicTitle = Clean(employee.AcademicTitle);
            employee.Department = Clean(employee.Department); employee.Position = Clean(employee.Position);
            employee.PassportNumber = Clean(employee.PassportNumber); employee.PassportIssuedBy = Clean(employee.PassportIssuedBy);
            employee.PhotoPath = Clean(employee.PhotoPath);
            foreach (PreviousWork work in employee.PreviousWorks)
            {
                if (work == null) continue;
                work.CompanyName = Clean(work.CompanyName); work.Address = Clean(work.Address); work.Phone = Clean(work.Phone);
                work.WorkPeriod = Clean(work.WorkPeriod); work.LastPosition = Clean(work.LastPosition); work.DismissalReason = Clean(work.DismissalReason);
            }
            foreach (OrderRecord record in employee.GetOrderRecords())
            {
                if (record == null) continue;
                record.OrderNumber = Clean(record.OrderNumber);
                PositionChange change = record as PositionChange;
                if (change != null) { change.NewPosition = Clean(change.NewPosition); change.NewDepartment = Clean(change.NewDepartment); change.Reason = Clean(change.Reason); }
                DisciplinaryAction action = record as DisciplinaryAction;
                if (action != null) { action.ActionType = Clean(action.ActionType); action.Description = Clean(action.Description); }
                Reward reward = record as Reward;
                if (reward != null) { reward.RewardType = Clean(reward.RewardType); reward.Description = Clean(reward.Description); }
            }
            employee.ReplacePreviousWorks(employee.PreviousWorks);
            employee.ReplacePositionChanges(employee.PositionChanges);
            employee.ReplaceDisciplinaryActions(employee.DisciplinaryActions);
            employee.ReplaceRewards(employee.Rewards);
        }

        private static string Clean(string value) { return (value ?? "").Trim(); }

    }
}
