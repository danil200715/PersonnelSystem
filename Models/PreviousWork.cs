
namespace PersonnelSystem.Models
{
    public class PreviousWork
    {
        public PreviousWork() { Id = System.Guid.NewGuid(); }
        public System.Guid Id { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string WorkPeriod { get; set; }
        public string LastPosition { get; set; }
        public string DismissalReason { get; set; }
    }
}
