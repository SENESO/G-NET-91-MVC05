using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAllPlans();
        PlanViewModel? GetPlanDetails(int id);
        UpdatePlanViewModel? GetPlanForUpdate(int id);
        bool HasActiveMemberships(int id);
        PlanResult UpdatePlan(int id, UpdatePlanViewModel model);
        PlanResult ToggleStatus(int id);
    }
}
