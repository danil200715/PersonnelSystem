using System;
using Newtonsoft.Json;

namespace PersonnelSystem.Models
{
    public abstract class OrderRecord
    {
        protected OrderRecord()
        {
            Id = Guid.NewGuid();
            OrderDate = DateTime.Today;
            OrderNumber = "";
        }

        public Guid Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderNumber { get; set; }
        [JsonIgnore]
        public abstract string RecordType { get; }

        public virtual string Validate(DateTime employmentDate)
        {
            if (Id == Guid.Empty) return "У кадровой записи отсутствует идентификатор.";
            if (OrderDate == DateTime.MinValue || OrderDate.Date > DateTime.Today || OrderDate.Date < employmentDate.Date)
                return "Дата кадрового приказа должна быть между датой приёма и сегодняшним днём.";
            if (string.IsNullOrWhiteSpace(OrderNumber) || OrderNumber.Trim().Length > 50)
                return "Укажите корректный номер кадрового приказа (до 50 символов).";
            return null;
        }
    }
}
