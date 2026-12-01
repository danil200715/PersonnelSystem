using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using PersonnelSystem.Models;
using PersonnelSystem.Services;

namespace PersonnelSystem.Managers
{
    public class JsonEmployeeRepository : IEmployeeRepository
    {
        private readonly string dataFolder;
        private readonly string seedMarker;
        private readonly IEmployeeValidator validator;

        public JsonEmployeeRepository() : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Employees"), new EmployeeValidator()) { }
        public JsonEmployeeRepository(string folder) : this(folder, new EmployeeValidator()) { }
        public JsonEmployeeRepository(string folder, IEmployeeValidator validator)
        {
            if (string.IsNullOrWhiteSpace(folder)) throw new ArgumentException("Не задана папка хранилища.", "folder");
            if (validator == null) throw new ArgumentNullException("validator");
            dataFolder = Path.GetFullPath(folder);
            this.validator = validator;
            Directory.CreateDirectory(dataFolder);
            seedMarker = Path.Combine(dataFolder, ".demo-seed-complete");
        }

        public string SeedVersion { get { return File.Exists(seedMarker) ? File.ReadAllText(seedMarker).Trim() : ""; } }
        public void SetSeedVersion(string version)
        {
            string temp = seedMarker + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temp, version ?? "");
                if (File.Exists(seedMarker)) File.Replace(temp, seedMarker, null, true);
                else File.Move(temp, seedMarker);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        public IList<Employee> GetAll()
        {
            var employees = new Dictionary<int, Employee>();
            var paths = new Dictionary<int, string>();
            foreach (string file in Directory.GetFiles(dataFolder, "*.json"))
            {
                try
                {
                    Employee employee = ReadUsableEmployee(file);
                    if (employee == null) employee = TryRestoreFromBackup(file);
                    if (employee == null) continue;
                    Employee ignored;
                    bool exists = employees.TryGetValue(employee.Id, out ignored);
                    string oldPath;
                    bool oldIsCanonical = exists && paths.TryGetValue(employee.Id, out oldPath) &&
                        string.Equals(Path.GetFileName(oldPath), Path.GetFileName(GetPath(employee.Id)), StringComparison.OrdinalIgnoreCase);
                    bool isCanonical = string.Equals(Path.GetFileName(file), Path.GetFileName(GetPath(employee.Id)), StringComparison.OrdinalIgnoreCase);
                    if (!exists || (isCanonical && !oldIsCanonical))
                    {
                        employees[employee.Id] = employee;
                        paths[employee.Id] = file;
                    }
                }
                catch (JsonException) { }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return employees.Values.OrderBy(x => x.FullName).ToList();
        }

        private Employee ReadUsableEmployee(string path)
        {
            try
            {
                Employee employee = JsonConvert.DeserializeObject<Employee>(File.ReadAllText(path));
                if (employee == null || employee.Id <= 0) return null;
                int expectedId;
                if (TryGetCanonicalId(path, out expectedId) && employee.Id != expectedId) return null;
                IList<string> errors = validator.Validate(employee);
                return errors != null && errors.Count == 0 ? employee : null;
            }
            catch (JsonException) { return null; }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        private Employee TryRestoreFromBackup(string path)
        {
            string[] backups;
            try { backups = Directory.GetFiles(Path.GetDirectoryName(path), Path.GetFileName(path) + ".*.bak"); }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }

            int expectedId;
            bool hasExpectedId = TryGetCanonicalId(path, out expectedId);
            foreach (string backup in backups.OrderByDescending(File.GetLastWriteTimeUtc))
            {
                Employee employee = ReadUsableEmployee(backup);
                if (employee == null || (hasExpectedId && employee.Id != expectedId)) continue;

                string temp = path + "." + Guid.NewGuid().ToString("N") + ".restore.tmp";
                try
                {
                    File.Copy(backup, temp);
                    if (File.Exists(path)) File.Replace(temp, path, null, true);
                    else File.Move(temp, path);
                    return employee;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                catch (NotSupportedException) { }
                finally
                {
                    try { if (File.Exists(temp)) File.Delete(temp); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
            return null;
        }

        private bool TryGetCanonicalId(string path, out int id)
        {
            id = 0;
            string name = Path.GetFileName(path);
            const string prefix = "employee_";
            const string extension = ".json";
            if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                !name.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) return false;
            return int.TryParse(name.Substring(prefix.Length, name.Length - prefix.Length - extension.Length), out id) && id > 0;
        }

        public Employee GetById(int id) { return GetAll().FirstOrDefault(x => x.Id == id); }
        public bool HasEmployeeFiles() { return Directory.GetFiles(dataFolder, "*.json").Length > 0; }

        public bool SeedIfEmpty(IList<Employee> employees)
        {
            if (employees == null) throw new ArgumentNullException("employees");
            if (employees.Count == 0 || !string.IsNullOrEmpty(SeedVersion) || HasEmployeeFiles()) return false;
            var temps = new List<string>();
            var created = new List<string>();
            try
            {
                for (int i = 0; i < employees.Count; i++)
                {
                    employees[i].Id = i + 1;
                    string target = GetPath(employees[i].Id);
                    string temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
                    File.WriteAllText(temp, JsonConvert.SerializeObject(employees[i], Formatting.Indented));
                    temps.Add(temp);
                }
                for (int i = 0; i < employees.Count; i++)
                {
                    string target = GetPath(employees[i].Id);
                    if (File.Exists(target)) throw new IOException("Хранилище изменилось во время заполнения.");
                    File.Move(temps[i], target);
                    created.Add(target);
                }
                SetSeedVersion("demo-v2");
                return true;
            }
            catch
            {
                foreach (string path in created) if (File.Exists(path)) File.Delete(path);
                throw;
            }
            finally { foreach (string path in temps) if (File.Exists(path)) File.Delete(path); }
        }

        public void Add(Employee employee)
        {
            var ids = new HashSet<int>(GetAll().Select(x => x.Id));
            employee.Id = 1;
            while (ids.Contains(employee.Id) || File.Exists(GetPath(employee.Id))) employee.Id++;
            WriteNew(employee);
        }

        public void Update(Employee employee)
        {
            string target = GetPath(employee.Id);
            if (!File.Exists(target)) throw new FileNotFoundException("Карточка сотрудника не найдена.", target);
            WriteReplacing(target, employee);
        }

        public void Delete(int id)
        {
            string target = GetPath(id);
            if (!File.Exists(target)) throw new FileNotFoundException("Карточка сотрудника не найдена.", target);
            string backup = target + "." + Guid.NewGuid().ToString("N") + ".bak";
            File.Copy(target, backup);
            File.Delete(target);
        }

        private void WriteNew(Employee employee)
        {
            string target = GetPath(employee.Id);
            string temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                if (File.Exists(target)) throw new IOException("Идентификатор сотрудника уже занят.");
                File.WriteAllText(temp, JsonConvert.SerializeObject(employee, Formatting.Indented));
                File.Move(temp, target);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        private void WriteReplacing(string target, Employee employee)
        {
            string temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
            string backup = target + "." + Guid.NewGuid().ToString("N") + ".bak";
            try
            {
                File.WriteAllText(temp, JsonConvert.SerializeObject(employee, Formatting.Indented));
                File.Replace(temp, target, backup, true);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        private string GetPath(int id) { return Path.Combine(dataFolder, "employee_" + id + ".json"); }
    }
}
