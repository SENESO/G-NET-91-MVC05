using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository, IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            return _mapper.Map<IEnumerable<SessionViewModel>>(_sessionRepository.GetAllWithTrainer());
        }

        public SessionViewModel? GetSessionDetails(int id)
        {
            var session = _sessionRepository.GetByIdWithTrainer(id);
            return session == null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public CreateSessionViewModel GetCreateModel()
        {
            return new CreateSessionViewModel { Trainers = GetTrainerItems() };
        }

        public SessionResult CreateSession(CreateSessionViewModel model)
        {
            var result = Validate(model.TrainerId, model.StartDate, model.EndDate);
            if (result != SessionResult.Success)
                return result;

            var session = _mapper.Map<Session>(model);
            session.CreatedAt = DateTime.Now;
            _sessionRepository.Add(session);
            _sessionRepository.SaveChanges();
            return SessionResult.Success;
        }

        public UpdateSessionViewModel? GetSessionForUpdate(int id)
        {
            var session = _sessionRepository.GetById(id);
            if (session == null)
                return null;

            var model = _mapper.Map<UpdateSessionViewModel>(session);
            model.Trainers = GetTrainerItems();
            return model;
        }

        public SessionResult UpdateSession(int id, UpdateSessionViewModel model)
        {
            var session = _sessionRepository.GetById(id);
            if (session == null)
                return SessionResult.NotFound;
            if (session.StartDate <= DateTime.Now)
                return SessionResult.NotUpcoming;

            var result = Validate(model.TrainerId, model.StartDate, model.EndDate);
            if (result != SessionResult.Success)
                return result;

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;
            _sessionRepository.Update(session);
            _sessionRepository.SaveChanges();
            return SessionResult.Success;
        }

        public SessionResult DeleteSession(int id)
        {
            var session = _sessionRepository.GetById(id);
            if (session == null)
                return SessionResult.NotFound;
            if (session.Status == "Ongoing")
                return SessionResult.Ongoing;

            _sessionRepository.Delete(session);
            _sessionRepository.SaveChanges();
            return SessionResult.Success;
        }

        private SessionResult Validate(int trainerId, DateTime startDate, DateTime endDate)
        {
            if (!_sessionRepository.TrainerExists(trainerId))
                return SessionResult.TrainerNotFound;
            if (startDate <= DateTime.Now)
                return SessionResult.StartDateInPast;
            if (endDate <= startDate)
                return SessionResult.EndDateBeforeStartDate;
            return SessionResult.Success;
        }

        private IEnumerable<SelectListItem> GetTrainerItems()
        {
            return _sessionRepository.GetTrainers()
                .Select(t => new SelectListItem(t.Name, t.Id.ToString()));
        }
    }
}
