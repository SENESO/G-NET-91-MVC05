using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public IActionResult Index()
        {
            return View(_membershipService.GetAllMemberships());
        }

        public IActionResult Create(int? memberId)
        {
            return View(_membershipService.GetCreateModel(memberId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateMembershipViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var createModel = _membershipService.GetCreateModel(model.MemberId);
                model.Members = createModel.Members;
                model.Plans = createModel.Plans;
                return View(model);
            }

            var result = _membershipService.CreateMembership(model);
            if (result != MembershipResult.Success)
            {
                TempData["ErrorMessage"] = result switch
                {
                    MembershipResult.MemberNotFound => "Member not found.",
                    MembershipResult.PlanNotFound => "Plan not found.",
                    MembershipResult.PlanInactive => "This plan is inactive and cannot be sold.",
                    _ => "Member already has an active membership."
                };
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Membership created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int memberId)
        {
            var result = _membershipService.CancelMembership(memberId);
            if (result == MembershipResult.Success)
                TempData["SuccessMessage"] = "Membership cancelled.";
            else
                TempData["ErrorMessage"] = "No current membership found for this member.";

            return RedirectToAction(nameof(Index));
        }
    }
}
