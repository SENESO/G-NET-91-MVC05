using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels
{
    public class UpdatePlanViewModel
    {
        public int Id { get; set; }

        // shown read-only, not updated
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Display(Name = "Duration (days)")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
