using AutoMapper;
using GymManagement.Repositories;
using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            return _mapper.Map<IEnumerable<PlanViewModel>>(_planRepository.GetAll());
        }

        public PlanViewModel? GetPlanDetails(int id)
        {
            var plan = _planRepository.GetById(id);
            return plan == null ? null : _mapper.Map<PlanViewModel>(plan);
        }

        public UpdatePlanViewModel? GetPlanForUpdate(int id)
        {
            var plan = _planRepository.GetById(id);
            return plan == null ? null : _mapper.Map<UpdatePlanViewModel>(plan);
        }

        public bool HasActiveMemberships(int id)
        {
            return _planRepository.HasActiveMemberships(id);
        }

        public PlanResult UpdatePlan(int id, UpdatePlanViewModel model)
        {
            var plan = _planRepository.GetById(id);
            if (plan == null)
                return PlanResult.NotFound;

            if (_planRepository.HasActiveMemberships(id))
                return PlanResult.HasActiveMemberships;

            _mapper.Map(model, plan);
            plan.UpdatedAt = DateTime.Now;
            _planRepository.Update(plan);
            _planRepository.SaveChanges();
            return PlanResult.Success;
        }

        public PlanResult ToggleStatus(int id)
        {
            var plan = _planRepository.GetById(id);
            if (plan == null)
                return PlanResult.NotFound;

            // activating is always allowed, deactivating is not while members are on the plan
            if (plan.IsActive && _planRepository.HasActiveMemberships(id))
                return PlanResult.HasActiveMemberships;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            _planRepository.Update(plan);
            _planRepository.SaveChanges();
            return plan.IsActive ? PlanResult.Activated : PlanResult.Deactivated;
        }
    }
}
