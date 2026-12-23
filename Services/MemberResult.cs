namespace GymManagement.Services
{
    public enum MemberResult
    {
        Success,
        NotFound,
        EmailExists,
        PhoneExists,
        HasActiveMembership,
        InvalidPhoto
    }
}
