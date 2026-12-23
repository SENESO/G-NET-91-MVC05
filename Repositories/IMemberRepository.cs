using GymManagement.Models;

namespace GymManagement.Repositories
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        bool EmailExists(string email, int? excludeId = null);
        bool PhoneExists(string phone, int? excludeId = null);
        bool HasActiveMembership(int memberId);
    }
}
