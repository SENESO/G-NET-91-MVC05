using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public override IEnumerable<Member> GetAll()
        {
            return DbContext.Members.AsNoTracking()
                .Include(m => m.MemberPlans).ThenInclude(mp => mp.Plan)
                .OrderBy(m => m.Name).ToList();
        }

        public override Member? GetById(int id)
        {
            return DbContext.Members
                .Include(m => m.MemberPlans).ThenInclude(mp => mp.Plan)
                .FirstOrDefault(m => m.Id == id);
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return DbContext.Members.Any(m => m.Email == email && m.Id != excludeId);
        }

        public bool PhoneExists(string phone, int? excludeId = null)
        {
            return DbContext.Members.Any(m => m.Phone == phone && m.Id != excludeId);
        }

        public bool HasActiveMembership(int memberId)
        {
            return DbContext.MemberPlans.Any(mp => mp.MemberId == memberId && mp.EndDate > DateTime.Now);
        }
    }
}
