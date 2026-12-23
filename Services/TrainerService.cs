using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var trainers = _trainerRepository.GetAll();
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public TrainerDetailsViewModel? GetTrainerDetails(int id)
        {
            var trainer = _trainerRepository.GetById(id);
            if (trainer == null)
                return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public TrainerResult CreateTrainer(CreateTrainerViewModel model)
        {
            if (model.DateOfBirth.Date > DateTime.Today.AddYears(-16))
                return TrainerResult.UnderAge;

            if (_trainerRepository.EmailExists(model.Email))
                return TrainerResult.EmailExists;

            if (_trainerRepository.PhoneExists(model.Phone))
                return TrainerResult.PhoneExists;

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Today;
            trainer.CreatedAt = DateTime.Now;
            _trainerRepository.Add(trainer);
            _trainerRepository.SaveChanges();
            return TrainerResult.Success;
        }

        public UpdateTrainerViewModel? GetTrainerForUpdate(int id)
        {
            var trainer = _trainerRepository.GetById(id);
            if (trainer == null)
                return null;

            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public TrainerResult UpdateTrainer(int id, UpdateTrainerViewModel model)
        {
            var trainer = _trainerRepository.GetById(id);
            if (trainer == null)
                return TrainerResult.NotFound;

            if (_trainerRepository.EmailExists(model.Email, id))
                return TrainerResult.EmailExists;

            if (_trainerRepository.PhoneExists(model.Phone, id))
                return TrainerResult.PhoneExists;

            // map onto the existing trainer, so name and hire date stay as they are
            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;
            _trainerRepository.Update(trainer);
            _trainerRepository.SaveChanges();
            return TrainerResult.Success;
        }

        public TrainerResult DeleteTrainer(int id)
        {
            var trainer = _trainerRepository.GetById(id);
            if (trainer == null)
                return TrainerResult.NotFound;

            if (_trainerRepository.HasSessions(id))
                return TrainerResult.HasSessions;

            _trainerRepository.Delete(trainer);
            _trainerRepository.SaveChanges();
            return TrainerResult.Success;
        }
    }
}
