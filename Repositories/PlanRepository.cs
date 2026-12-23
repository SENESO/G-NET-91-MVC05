using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        public PlanRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public override IEnumerable<Plan> GetAll()
        {
            return DbContext.Plans.AsNoTracking().OrderBy(p => p.Id).ToList();
        }

        public bool HasActiveMemberships(int planId)
        {
            return DbContext.MemberPlans.Any(mp => mp.PlanId == planId && mp.EndDate > DateTime.Now);
        }
    }
}
