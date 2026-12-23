using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public override IEnumerable<Trainer> GetAll()
        {
            return DbContext.Trainers.AsNoTracking().OrderBy(t => t.Name).ToList();
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return DbContext.Trainers.Any(t => t.Email == email && t.Id != excludeId);
        }

        public bool PhoneExists(string phone, int? excludeId = null)
        {
            return DbContext.Trainers.Any(t => t.Phone == phone && t.Id != excludeId);
        }

        public bool HasSessions(int trainerId)
        {
            return DbContext.Sessions.Any(s => s.TrainerId == trainerId);
        }
    }
}
