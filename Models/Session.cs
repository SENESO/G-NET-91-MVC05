using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class Session
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming" :
            EndDate > DateTime.Now ? "Ongoing" : "Completed";

        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;
    }
}
