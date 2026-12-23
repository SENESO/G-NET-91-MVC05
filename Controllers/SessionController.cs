using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public IActionResult Index()
        {
            return View(_sessionService.GetAllSessions());
        }

        public IActionResult Details(int id)
        {
            var session = _sessionService.GetSessionDetails(id);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        public IActionResult Create()
        {
            return View(_sessionService.GetCreateModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateSessionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Trainers = _sessionService.GetCreateModel().Trainers;
                return View(model);
            }

            var result = _sessionService.CreateSession(model);
            if (result != SessionResult.Success)
            {
                ModelState.AddModelError(string.Empty, GetErrorMessage(result));
                model.Trainers = _sessionService.GetCreateModel().Trainers;
                return View(model);
            }

            TempData["SuccessMessage"] = "Session created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var session = _sessionService.GetSessionDetails(id);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            if (session.Status != "Upcoming")
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited.";
                return RedirectToAction(nameof(Index));
            }
            return View(_sessionService.GetSessionForUpdate(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UpdateSessionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Trainers = _sessionService.GetCreateModel().Trainers;
                return View(model);
            }

            var result = _sessionService.UpdateSession(id, model);
            if (result == SessionResult.NotFound || result == SessionResult.NotUpcoming)
            {
                TempData["ErrorMessage"] = GetErrorMessage(result);
                return RedirectToAction(nameof(Index));
            }
            if (result != SessionResult.Success)
            {
                ModelState.AddModelError(string.Empty, GetErrorMessage(result));
                model.Trainers = _sessionService.GetCreateModel().Trainers;
                return View(model);
            }

            TempData["SuccessMessage"] = "Session updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var session = _sessionService.GetSessionDetails(id);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _sessionService.DeleteSession(id);
            if (result == SessionResult.Success)
                TempData["SuccessMessage"] = "Session deleted successfully.";
            else
                TempData["ErrorMessage"] = GetErrorMessage(result);

            return RedirectToAction(nameof(Index));
        }

        private static string GetErrorMessage(SessionResult result)
        {
            return result switch
            {
                SessionResult.NotFound => "Session not found.",
                SessionResult.TrainerNotFound => "Trainer not found.",
                SessionResult.StartDateInPast => "Start date must be in the future.",
                SessionResult.EndDateBeforeStartDate => "End date must be after start date.",
                SessionResult.NotUpcoming => "Only upcoming sessions can be edited.",
                SessionResult.Ongoing => "Ongoing sessions cannot be deleted.",
                _ => "Something went wrong."
            };
        }
    }
}
