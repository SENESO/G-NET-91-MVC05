namespace GymManagement.Services
{
    public enum MembershipResult
    {
        Success,
        MemberNotFound,
        PlanNotFound,
        PlanInactive,
        HasActiveMembership,
        NoCurrentMembership
    }
}
