using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public IEnumerable<Session> GetAllWithTrainer()
        {
            return DbContext.Sessions.AsNoTracking()
                .Include(s => s.Trainer)
                .OrderBy(s => s.StartDate).ToList();
        }

        public Session? GetByIdWithTrainer(int id)
        {
            return DbContext.Sessions
                .Include(s => s.Trainer)
                .FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Trainer> GetTrainers()
        {
            return DbContext.Trainers.AsNoTracking().OrderBy(t => t.Name).ToList();
        }

        public bool TrainerExists(int trainerId)
        {
            return DbContext.Trainers.Any(t => t.Id == trainerId);
        }
    }
}
