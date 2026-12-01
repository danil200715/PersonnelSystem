
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Newtonsoft.Json;

namespace PersonnelSystem.Models
{
    public class Employee
    {
        private List<PreviousWork> previousWorks;
        private List<PositionChange> positionChanges;
        private List<DisciplinaryAction> disciplinaryActions;
        private List<Reward> rewards;

        public Employee()
        {
            FullName = Gender = BirthPlace = Address = Phone = EducationLevel = Institution = Specialty = EducationDocument = "";
            Degree = AcademicTitle = "Не имеется";
            Department = Position = PassportNumber = PassportIssuedBy = PhotoPath = "";
            previousWorks = new List<PreviousWork>(); positionChanges = new List<PositionChange>();
            disciplinaryActions = new List<DisciplinaryAction>(); rewards = new List<Reward>();
        }
        public int Id { get; set; }

        // Личные данные
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string BirthPlace { get; set; }

        // Контактные данные
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        // Образование
        public string EducationLevel { get; set; }
        public string Institution { get; set; }
        public int GraduationYear { get; set; }
        public string Specialty { get; set; }
        public string EducationDocument { get; set; }

        // Ученая степень и звание
        public string Degree { get; set; }
        public string AcademicTitle { get; set; }

        // Работа в университете
        public string Department { get; set; }
        public string Position { get; set; }
        public DateTime WorkStartDate { get; set; }

        // Паспортные данные
        public string PassportNumber { get; set; }
        public DateTime PassportDate { get; set; }
        public string PassportIssuedBy { get; set; }

        // Фотография
        public string PhotoPath { get; set; }

        // Связанные сведения
        [JsonProperty]
        public IList<PreviousWork> PreviousWorks { get { return new ReadOnlyCollection<PreviousWork>(previousWorks); } private set { previousWorks = value == null ? new List<PreviousWork>() : new List<PreviousWork>(value); } }
        [JsonProperty]
        public IList<PositionChange> PositionChanges { get { return new ReadOnlyCollection<PositionChange>(positionChanges); } private set { positionChanges = value == null ? new List<PositionChange>() : new List<PositionChange>(value); } }
        [JsonProperty]
        public IList<DisciplinaryAction> DisciplinaryActions { get { return new ReadOnlyCollection<DisciplinaryAction>(disciplinaryActions); } private set { disciplinaryActions = value == null ? new List<DisciplinaryAction>() : new List<DisciplinaryAction>(value); } }
        [JsonProperty]
        public IList<Reward> Rewards { get { return new ReadOnlyCollection<Reward>(rewards); } private set { rewards = value == null ? new List<Reward>() : new List<Reward>(value); } }

        public void ReplacePreviousWorks(IEnumerable<PreviousWork> value) { previousWorks = value == null ? new List<PreviousWork>() : new List<PreviousWork>(value); }
        public void ReplacePositionChanges(IEnumerable<PositionChange> value) { positionChanges = value == null ? new List<PositionChange>() : new List<PositionChange>(value); }
        public void ReplaceDisciplinaryActions(IEnumerable<DisciplinaryAction> value) { disciplinaryActions = value == null ? new List<DisciplinaryAction>() : new List<DisciplinaryAction>(value); }
        public void ReplaceRewards(IEnumerable<Reward> value) { rewards = value == null ? new List<Reward>() : new List<Reward>(value); }

        public IEnumerable<OrderRecord> GetOrderRecords()
        {
            foreach (PositionChange record in positionChanges) yield return record;
            foreach (DisciplinaryAction record in disciplinaryActions) yield return record;
            foreach (Reward record in rewards) yield return record;
        }
    }
}
