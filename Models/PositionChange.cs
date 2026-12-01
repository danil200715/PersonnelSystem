
using System;

namespace PersonnelSystem.Models
{
    public class PositionChange : OrderRecord
    {
        public string NewPosition { get; set; }
        public string NewDepartment { get; set; }
        public string Reason { get; set; }
        public override string RecordType { get { return "Кадровое перемещение"; } }

        public override string Validate(DateTime employmentDate)
        {
            string error = base.Validate(employmentDate);
            if (error != null) return error;
            if (string.IsNullOrWhiteSpace(NewPosition) || NewPosition.Trim().Length > 120) return "Укажите новую должность (до 120 символов).";
            if (string.IsNullOrWhiteSpace(NewDepartment) || NewDepartment.Trim().Length > 120) return "Укажите новое подразделение (до 120 символов).";
            return null;
        }
    }
}
