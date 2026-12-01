using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using PersonnelSystem.Models;

namespace PersonnelSystem.Services
{
    public class EmployeeValidator : IEmployeeValidator
    {
        public IList<string> Validate(Employee employee)
        {
            var errors = new List<string>();
            if (employee == null) { errors.Add("Карточка сотрудника не задана."); return errors; }
            if (employee.Id < 0) errors.Add("Идентификатор сотрудника не может быть отрицательным.");
            if (string.IsNullOrWhiteSpace(employee.FullName) || employee.FullName.Length < 5 || employee.FullName.Length > 120 ||
                employee.FullName.Any(c => !char.IsLetter(c) && !char.IsWhiteSpace(c) && c != '-' && c != '.' && c != '\'' && c != '’'))
                errors.Add("ФИО: укажите 5–120 символов, только буквы, пробелы, дефис или точку.");
            if (employee.Gender != "Мужской" && employee.Gender != "Женский") errors.Add("Пол: выберите значение из списка.");
            CheckLength(employee.Department, 120, "Подразделение", errors, true);
            CheckLength(employee.Position, 120, "Должность", errors, true);
            if (employee.BirthDate == DateTime.MinValue || employee.BirthDate.Date > DateTime.Today) errors.Add("Дата рождения должна быть заполнена и не может быть в будущем.");
            if (employee.WorkStartDate == DateTime.MinValue || employee.WorkStartDate.Date > DateTime.Today) errors.Add("Дата приёма на работу должна быть заполнена и не может быть в будущем.");
            if (employee.BirthDate != DateTime.MinValue && employee.WorkStartDate != DateTime.MinValue && employee.WorkStartDate.Date < employee.BirthDate.Date)
                errors.Add("Дата приёма на работу не может быть раньше даты рождения.");
            if (employee.GraduationYear < 1900 || employee.GraduationYear > DateTime.Today.Year) errors.Add("Год окончания обучения должен быть от 1900 до текущего года.");
            CheckLength(employee.Email, 254, "Email", errors, false);
            if (!string.IsNullOrWhiteSpace(employee.Email) &&
                (!Regex.IsMatch(employee.Email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$") || employee.Email.Contains("..")))
                errors.Add("Email: укажите адрес вида name@example.ru без пробелов.");
            CheckPhone(employee.Phone, errors);
            CheckLength(employee.Address, 250, "Адрес", errors, false);
            CheckLength(employee.BirthPlace, 150, "Место рождения", errors, false);
            CheckLength(employee.Institution, 200, "Учебное заведение", errors, false);
            CheckLength(employee.Specialty, 150, "Специальность", errors, false);
            CheckLength(employee.PassportNumber, 40, "Номер паспорта", errors, false);
            if (employee.PassportDate != DateTime.MinValue && employee.PassportDate.Date > DateTime.Today) errors.Add("Дата выдачи паспорта не может быть в будущем.");

            var recordIds = new HashSet<Guid>();
            var previousWorks = employee.PreviousWorks ?? new List<PreviousWork>();
            foreach (PreviousWork work in previousWorks)
            {
                if (work == null) { errors.Add("Предыдущее место работы содержит пустую запись."); continue; }
                AddRecordId(work.Id, recordIds, errors);
                CheckLength(work.CompanyName, 200, "Организация в предыдущем месте работы", errors, true);
                CheckLength(work.LastPosition, 120, "Должность в предыдущем месте работы", errors, true);
                CheckLength(work.WorkPeriod, 80, "Период предыдущей работы", errors, true);
                CheckLength(work.Address, 250, "Адрес предыдущего места работы", errors, false);
                CheckLength(work.Phone, 30, "Телефон предыдущего места работы", errors, false);
                DateTime start, end;
                if (!HasPeriodSeparator(work.WorkPeriod)) errors.Add("Период предыдущей работы: укажите обе даты или года начала и окончания.");
                else
                {
                    if (!TryParsePeriod(work.WorkPeriod, out start, out end)) errors.Add("Период предыдущей работы: используйте формат 2018–2022 или 01.04.2018 – 31.05.2022.");
                    else
                    {
                        if (end.Date < start.Date) errors.Add("В предыдущем месте работы дата увольнения не может быть раньше даты приёма.");
                        if (start.Date > DateTime.Today || end.Date > DateTime.Today) errors.Add("Даты предыдущей работы не могут быть в будущем.");
                        if (employee.BirthDate != DateTime.MinValue && start.Date < employee.BirthDate.Date) errors.Add("Предыдущая работа не может начинаться до даты рождения сотрудника.");
                    }
                }
            }

            foreach (OrderRecord record in employee.GetOrderRecords())
            {
                if (record == null) { errors.Add("Кадровая история содержит пустую запись."); continue; }
                AddRecordId(record.Id, recordIds, errors);
                string error = record.Validate(employee.WorkStartDate);
                if (error != null) errors.Add(record.RecordType + ": " + error);
            }
            return errors;
        }

        private static void CheckPhone(string phone, IList<string> errors)
        {
            if (string.IsNullOrWhiteSpace(phone)) return;
            string value = phone.Trim();
            int digits = value.Count(char.IsDigit);
            if (digits < 5 || digits > 15 || value.Any(c => !char.IsDigit(c) && c != '+' && c != '-' && c != '(' && c != ')' && !char.IsWhiteSpace(c)) ||
                (value.Contains("+") && (value.IndexOf('+') != 0 || value.LastIndexOf('+') != 0)))
                errors.Add("Телефон: используйте 5–15 цифр; допустимы +, пробелы, дефисы и скобки.");
        }

        private static void CheckLength(string value, int maxLength, string label, IList<string> errors, bool required)
        {
            if (required && string.IsNullOrWhiteSpace(value)) errors.Add(label + ": поле обязательно.");
            else if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length > maxLength) errors.Add(label + ": максимальная длина " + maxLength + " символов.");
        }

        private static void AddRecordId(Guid id, ISet<Guid> used, IList<string> errors)
        {
            if (id == Guid.Empty || !used.Add(id)) errors.Add("Кадровая запись имеет пустой или повторяющийся идентификатор.");
        }

        private static bool HasPeriodSeparator(string value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                (value.IndexOf('-') >= 0 || value.IndexOf('–') >= 0 || value.IndexOf('—') >= 0 || value.IndexOf(" по ", StringComparison.CurrentCultureIgnoreCase) >= 0);
        }

        private static bool TryParsePeriod(string value, out DateTime start, out DateTime end)
        {
            start = end = DateTime.MinValue;
            string[] parts = value.Split(new[] { " - ", " – ", " — ", " по ", "–", "—" }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 && value.IndexOf('-') >= 0) parts = value.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 2 && TryParseEndpoint(parts[0].Trim(), out start) && TryParseEndpoint(parts[1].Trim(), out end);
        }

        private static bool TryParseEndpoint(string value, out DateTime date)
        {
            if (value.StartsWith("с ", StringComparison.CurrentCultureIgnoreCase)) value = value.Substring(2).Trim();
            int year;
            if (int.TryParse(value, out year) && year >= 1800 && year <= DateTime.Today.Year)
            {
                date = new DateTime(year, 1, 1);
                return true;
            }
            return DateTime.TryParse(value, out date);
        }
    }
}
