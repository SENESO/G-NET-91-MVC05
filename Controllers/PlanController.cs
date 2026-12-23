using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult Index()
        {
            return View(_planService.GetAllPlans());
        }

        public IActionResult Details(int id)
        {
            var plan = _planService.GetPlanDetails(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        public IActionResult Edit(int id)
        {
            var plan = _planService.GetPlanForUpdate(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            if (_planService.HasActiveMemberships(id))
            {
                TempData["ErrorMessage"] = "This plan has active memberships and cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UpdatePlanViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _planService.UpdatePlan(id, model);
            if (result == PlanResult.NotFound)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            if (result == PlanResult.HasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This plan has active memberships and cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            var result = _planService.ToggleStatus(id);
            if (result == PlanResult.NotFound)
                TempData["ErrorMessage"] = "Plan not found.";
            else if (result == PlanResult.HasActiveMemberships)
                TempData["ErrorMessage"] = "This plan has active memberships and cannot be deactivated.";
            else
                TempData["SuccessMessage"] = result == PlanResult.Activated ? "Plan activated." : "Plan deactivated.";

            return RedirectToAction(nameof(Index));
        }
    }
}
