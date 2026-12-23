using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        TrainerDetailsViewModel? GetTrainerDetails(int id);
        TrainerResult CreateTrainer(CreateTrainerViewModel model);
        UpdateTrainerViewModel? GetTrainerForUpdate(int id);
        TrainerResult UpdateTrainer(int id, UpdateTrainerViewModel model);
        TrainerResult DeleteTrainer(int id);
    }
}
