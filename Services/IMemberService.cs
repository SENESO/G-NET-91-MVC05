using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        MemberDetailsViewModel? GetMemberDetails(int id);
        Task<MemberResult> CreateMember(CreateMemberViewModel model);
        UpdateMemberViewModel? GetMemberForUpdate(int id);
        Task<MemberResult> UpdateMember(int id, UpdateMemberViewModel model);
        MemberResult DeleteMember(int id);
        string? GetMemberPhoto(int id);
    }
}
