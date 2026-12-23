using GymManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Range(1, 2, ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        [Range(1, 9000, ErrorMessage = "Building number must be positive")]
        [Display(Name = "Building Number")]
        public int? BuildingNumber { get; set; }

        [StringLength(100)]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Street can contain letters, numbers and spaces only")]
        public string? Street { get; set; }

        [StringLength(50)]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "City can contain letters, numbers and spaces only")]
        public string? City { get; set; }

        [Required]
        [Range(1, 6, ErrorMessage = "Specialty is required")]
        [Display(Name = "Specialty")]
        public TrainerSpeciality Speciality { get; set; }
    }
}
