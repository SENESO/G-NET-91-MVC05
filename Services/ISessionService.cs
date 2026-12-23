using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        SessionViewModel? GetSessionDetails(int id);
        CreateSessionViewModel GetCreateModel();
        SessionResult CreateSession(CreateSessionViewModel model);
        UpdateSessionViewModel? GetSessionForUpdate(int id);
        SessionResult UpdateSession(int id, UpdateSessionViewModel model);
        SessionResult DeleteSession(int id);
    }
}
