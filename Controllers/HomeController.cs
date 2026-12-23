using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using GymManagement.Services;

namespace GymManagement.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IMemberService _memberService;
    private readonly ITrainerService _trainerService;
    private readonly IPlanService _planService;
    private readonly ISessionService _sessionService;
    private readonly IMembershipService _membershipService;

    public HomeController(ILogger<HomeController> logger, IMemberService memberService,
        ITrainerService trainerService, IPlanService planService,
        ISessionService sessionService, IMembershipService membershipService)
    {
        _logger = logger;
        _memberService = memberService;
        _trainerService = trainerService;
        _planService = planService;
        _sessionService = sessionService;
        _membershipService = membershipService;
    }

    public IActionResult Index()
    {
        ViewBag.MembersCount = _memberService.GetAllMembers().Count();
        ViewBag.TrainersCount = _trainerService.GetAllTrainers().Count();
        ViewBag.PlansCount = _planService.GetAllPlans().Count();
        ViewBag.SessionsCount = _sessionService.GetAllSessions().Count();
        ViewBag.ActiveMembershipsCount = _membershipService.GetAllMemberships().Count(m => m.Status == "Active");
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
