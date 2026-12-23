using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public enum TrainerSpeciality
    {
        [Display(Name = "General Fitness")]
        GeneralFitness = 0,
        [Display(Name = "Strength Training")]
        StrengthTraining = 1,
        Yoga = 2,
        Pilates = 3,
        CrossFit = 4,
        Boxing = 5,
        Cardio = 6
    }
}
