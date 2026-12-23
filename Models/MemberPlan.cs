using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class MemberPlan
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => EndDate < DateTime.Now ? "Expired" :
            StartDate > DateTime.Now ? "Upcoming" : "Active";

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
    }
}
