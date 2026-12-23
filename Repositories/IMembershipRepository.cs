using GymManagement.Models;

namespace GymManagement.Repositories
{
    public interface IMembershipRepository : IGenericRepository<MemberPlan>
    {
        IEnumerable<Member> GetMembers();
        IEnumerable<Plan> GetActivePlans();
        Member? GetMemberById(int id);
        Plan? GetPlanById(int id);
        bool HasMembershipAfter(int memberId, DateTime startDate);
        MemberPlan? GetCurrentMembership(int memberId);
    }
}
