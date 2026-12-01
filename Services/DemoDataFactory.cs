using System;
using System.Collections.Generic;
using PersonnelSystem.Models;

namespace PersonnelSystem.Services
{
    public static class DemoDataFactory
    {
        private sealed class StaffSeed
        {
            public string Name, Gender, Department, Position, Email, Phone, Specialty;
            public int BirthYear, HireYear;
        }

        public static IList<Employee> CreateTwelve()
        {
            var seeds = new[]
            {
                new StaffSeed { Name="Иванов Алексей Сергеевич", Gender="Мужской", Department="Отдел кадров", Position="Специалист", Email="ivanov@example.test", Phone="+7 (383) 200-00-01", Specialty="Управление персоналом", BirthYear=1992, HireYear=2018 },
                new StaffSeed { Name="Петрова Мария Андреевна", Gender="Женский", Department="Бухгалтерия", Position="Бухгалтер", Email="petrova@example.test", Phone="+7 (383) 200-00-10", Specialty="Экономика", BirthYear=1995, HireYear=2020 },
                new StaffSeed { Name="Смирнов Дмитрий Олегович", Gender="Мужской", Department="Учебный отдел", Position="Методист", Email="smirnov@example.test", Phone="+7 (383) 200-00-03", Specialty="Педагогика", BirthYear=1988, HireYear=2012 },
                new StaffSeed { Name="Кузнецова Анна Викторовна", Gender="Женский", Department="IT-отдел", Position="Системный администратор", Email="kuznetsova@example.test", Phone="+7 (383) 200-00-04", Specialty="Информационные системы", BirthYear=1997, HireYear=2021 },
                new StaffSeed { Name="Соколов Максим Игоревич", Gender="Мужской", Department="Юридический отдел", Position="Юрисконсульт", Email="sokolov@example.test", Phone="+7 (383) 200-00-05", Specialty="Юриспруденция", BirthYear=1985, HireYear=2010 },
                new StaffSeed { Name="Васильева Елена Павловна", Gender="Женский", Department="Факультет естественных наук", Position="Доцент", Email="vasilieva@example.test", Phone="+7 (383) 200-00-06", Specialty="Биология", BirthYear=1983, HireYear=2016 },
                new StaffSeed { Name="Морозов Андрей Николаевич", Gender="Мужской", Department="Библиотека", Position="Библиотекарь", Email="morozov@example.test", Phone="+7 (383) 200-00-07", Specialty="Библиотечное дело", BirthYear=1990, HireYear=2017 },
                new StaffSeed { Name="Новикова Ольга Сергеевна", Gender="Женский", Department="Международный отдел", Position="Ведущий специалист", Email="novikova@example.test", Phone="+7 (383) 200-00-08", Specialty="Лингвистика", BirthYear=1987, HireYear=2015 },
                new StaffSeed { Name="Фёдоров Павел Михайлович", Gender="Мужской", Department="Хозяйственный отдел", Position="Инженер", Email="fedorov@example.test", Phone="+7 (383) 200-00-09", Specialty="Инженерное дело", BirthYear=1981, HireYear=2013 },
                new StaffSeed { Name="Захарова Ирина Дмитриевна", Gender="Женский", Department="Научный отдел", Position="Научный сотрудник", Email="zakharova@example.test", Phone="+7 (383) 200-00-11", Specialty="Химия", BirthYear=1991, HireYear=2019 },
                new StaffSeed { Name="Волков Роман Евгеньевич", Gender="Мужской", Department="Спортивный комплекс", Position="Тренер", Email="volkov@example.test", Phone="+7 (383) 200-00-12", Specialty="Физическая культура", BirthYear=1986, HireYear=2012 },
                new StaffSeed { Name="Лебедева Наталья Ильинична", Gender="Женский", Department="Приёмная комиссия", Position="Секретарь", Email="lebedeva@example.test", Phone="+7 (383) 200-00-13", Specialty="Документоведение", BirthYear=1994, HireYear=2022 }
            };

            var employees = new List<Employee>();
            int index = 0;
            foreach (StaffSeed seed in seeds)
            {
                var employee = new Employee
                {
                    FullName = seed.Name, Gender = seed.Gender, BirthDate = new DateTime(seed.BirthYear, 4 + index % 8, 10 + index % 15),
                    BirthPlace = "г. Новосибирск", Address = "г. Новосибирск, ул. Университетская, д. " + (10 + index),
                    Phone = seed.Phone, Email = seed.Email, EducationLevel = "Высшее",
                    Institution = "Новосибирский государственный университет", GraduationYear = seed.BirthYear + 23,
                    Specialty = seed.Specialty, EducationDocument = "Диплом о высшем образовании (вымышленные демонстрационные данные)",
                    Degree = "Не имеется", AcademicTitle = "Не имеется", Department = seed.Department, Position = seed.Position,
                    WorkStartDate = new DateTime(seed.HireYear, 9, 1), PassportNumber = "4500 " + (100000 + index).ToString(),
                    PassportDate = new DateTime(seed.BirthYear + 20, 6, 15), PassportIssuedBy = "Тестовые данные",
                    PhotoPath = ""
                };
                ApplyHistory(employee, index);
                employees.Add(employee);
                index++;
            }
            return employees;
        }

        public static void ApplyHistory(Employee employee, int index)
        {
            int hireYear = employee.WorkStartDate.Year;
            employee.ReplacePreviousWorks(new[]
            {
                new PreviousWork { CompanyName="Учебный центр Новосибирска", LastPosition="Специалист", WorkPeriod=(hireYear - 4) + "–" + (hireYear - 1), Address="г. Новосибирск", Phone="+7 (383) 210-00-01", DismissalReason="Переход на новое место работы" }
            });
            employee.ReplacePositionChanges(new[]
            {
                new PositionChange { NewPosition=employee.Position, NewDepartment=employee.Department, Reason="Плановое кадровое перемещение", OrderNumber="К-" + (200 + index), OrderDate=new DateTime(hireYear + 2, 3, 1) }
            });
            employee.ReplaceRewards(new[]
            {
                new Reward { RewardType="Благодарность ректора", Description="За добросовестную работу", OrderNumber="П-" + (300 + index), OrderDate=new DateTime(hireYear + 3, 6, 1) }
            });
            employee.ReplaceDisciplinaryActions(index == 2 || index == 7 || index == 10
                ? (IEnumerable<DisciplinaryAction>)new[] { new DisciplinaryAction { ActionType="Замечание", Description="Демонстрационная запись", OrderNumber="В-" + (400 + index), OrderDate=new DateTime(hireYear + 1, 10, 1) } }
                : new DisciplinaryAction[0]);
        }
    }
}
