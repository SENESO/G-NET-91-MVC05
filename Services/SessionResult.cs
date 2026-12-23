namespace GymManagement.Services
{
    public enum SessionResult
    {
        Success,
        NotFound,
        TrainerNotFound,
        StartDateInPast,
        EndDateBeforeStartDate,
        NotUpcoming,
        Ongoing
    }
}
