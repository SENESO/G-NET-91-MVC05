using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public interface IMembershipService
    {
        IEnumerable<MembershipViewModel> GetAllMemberships();
        CreateMembershipViewModel GetCreateModel(int? memberId = null);
        MembershipResult CreateMembership(CreateMembershipViewModel model);
        MembershipResult CancelMembership(int memberId);
    }
}
