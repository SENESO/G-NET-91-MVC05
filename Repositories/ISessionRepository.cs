using GymManagement.Models;

namespace GymManagement.Repositories
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllWithTrainer();
        Session? GetByIdWithTrainer(int id);
        IEnumerable<Trainer> GetTrainers();
        bool TrainerExists(int trainerId);
    }
}
