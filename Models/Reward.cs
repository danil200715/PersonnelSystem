
using System;

namespace PersonnelSystem.Models
{
    public class Reward : OrderRecord
    {
        public string RewardType { get; set; }
        public string Description { get; set; }
        public override string RecordType { get { return "Награда или поощрение"; } }

        public override string Validate(DateTime employmentDate)
        {
            string error = base.Validate(employmentDate);
            if (error != null) return error;
            return string.IsNullOrWhiteSpace(RewardType) || RewardType.Trim().Length > 120 ? "Укажите вид поощрения (до 120 символов)." : null;
        }
    }
}
