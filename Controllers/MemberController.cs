using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;
        private readonly IWebHostEnvironment _environment;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService, IWebHostEnvironment environment)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
            _environment = environment;
        }

        public IActionResult Index()
        {
            return View(_memberService.GetAllMembers());
        }

        public IActionResult Details(int id)
        {
            var member = _memberService.GetMemberDetails(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model)
        {
            if (model.DateOfBirth > DateTime.Today)
                ModelState.AddModelError(nameof(model.DateOfBirth), "Date of birth cannot be in the future.");

            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMember(model);
            if (result == MemberResult.EmailExists)
            {
                ModelState.AddModelError(nameof(model.Email), "Email is already used by another member.");
                return View(model);
            }
            if (result == MemberResult.PhoneExists)
            {
                ModelState.AddModelError(nameof(model.Phone), "Phone is already used by another member.");
                return View(model);
            }
            if (result == MemberResult.InvalidPhoto)
            {
                ModelState.AddModelError(nameof(model.PhotoFile), "Photo must be a JPG or PNG image up to 5 MB.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var member = _memberService.GetMemberForUpdate(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMember(id, model);
            if (result == MemberResult.NotFound)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            if (result == MemberResult.EmailExists)
            {
                ModelState.AddModelError(nameof(model.Email), "Email is already used by another member.");
                return View(model);
            }
            if (result == MemberResult.PhoneExists)
            {
                ModelState.AddModelError(nameof(model.Phone), "Phone is already used by another member.");
                return View(model);
            }
            if (result == MemberResult.InvalidPhoto)
            {
                ModelState.AddModelError(nameof(model.PhotoFile), "Photo must be a JPG or PNG image up to 5 MB.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var member = _memberService.GetMemberDetails(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _memberService.DeleteMember(id);
            if (result == MemberResult.NotFound)
                TempData["ErrorMessage"] = "Member not found.";
            else if (result == MemberResult.HasActiveMembership)
                TempData["ErrorMessage"] = "Member cannot be deleted because he has an active membership.";
            else
                TempData["SuccessMessage"] = "Member deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Picture(int id)
        {
            var photo = _memberService.GetMemberPhoto(id);
            if (photo != null)
            {
                var file = _attachmentService.GetFile(photo, "members");
                if (file != null)
                    return File(file.Value.Stream, file.Value.ContentType);
            }

            var defaultAvatar = Path.Combine(_environment.WebRootPath, "images", "default-avatar.png");
            return PhysicalFile(defaultAvatar, "image/png");
        }
    }
}
