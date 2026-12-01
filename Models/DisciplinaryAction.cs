
using System;

namespace PersonnelSystem.Models
{
    public class DisciplinaryAction : OrderRecord
    {
        public string ActionType { get; set; }
        public string Description { get; set; }
        public override string RecordType { get { return "Дисциплинарное взыскание"; } }

        public override string Validate(DateTime employmentDate)
        {
            string error = base.Validate(employmentDate);
            if (error != null) return error;
            return string.IsNullOrWhiteSpace(ActionType) || ActionType.Trim().Length > 120 ? "Укажите вид взыскания (до 120 символов)." : null;
        }
    }
}
