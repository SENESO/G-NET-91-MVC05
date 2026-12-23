using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class MembershipRepository : GenericRepository<MemberPlan>, IMembershipRepository
    {
        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        // current memberships only: active now, or starting soon
        public override IEnumerable<MemberPlan> GetAll()
        {
            return DbContext.MemberPlans.AsNoTracking()
                .Include(mp => mp.Member)
                .Include(mp => mp.Plan)
                .Where(mp => mp.EndDate > DateTime.Now)
                .OrderBy(mp => mp.EndDate).ToList();
        }

        public IEnumerable<Member> GetMembers()
        {
            return DbContext.Members.AsNoTracking().OrderBy(m => m.Name).ToList();
        }

        public IEnumerable<Plan> GetActivePlans()
        {
            return DbContext.Plans.AsNoTracking()
                .Where(p => p.IsActive).ToList().OrderBy(p => p.Price).ToList();
        }

        public Member? GetMemberById(int id) => DbContext.Members.Find(id);
        public Plan? GetPlanById(int id) => DbContext.Plans.Find(id);

        public bool HasMembershipAfter(int memberId, DateTime startDate)
        {
            return DbContext.MemberPlans.Any(mp => mp.MemberId == memberId && mp.EndDate > startDate);
        }

        public MemberPlan? GetCurrentMembership(int memberId)
        {
            return DbContext.MemberPlans
                .Where(mp => mp.MemberId == memberId && mp.EndDate > DateTime.Now)
                .OrderBy(mp => mp.StartDate)
                .FirstOrDefault();
        }
    }
}
