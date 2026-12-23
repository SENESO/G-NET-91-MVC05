namespace GymManagement.Services
{
    public enum TrainerResult
    {
        Success,
        NotFound,
        EmailExists,
        PhoneExists,
        HasSessions,
        UnderAge
    }
}
