using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public IEnumerable<MembershipViewModel> GetAllMemberships()
        {
            return _mapper.Map<IEnumerable<MembershipViewModel>>(_membershipRepository.GetAll());
        }

        public CreateMembershipViewModel GetCreateModel(int? memberId = null)
        {
            return new CreateMembershipViewModel
            {
                MemberId = memberId ?? 0,
                Members = _membershipRepository.GetMembers()
                    .Select(m => new SelectListItem(m.Name, m.Id.ToString())),
                Plans = _membershipRepository.GetActivePlans()
                    .Select(p => new SelectListItem($"{p.Name} - {p.Price:N0} EGP", p.Id.ToString()))
            };
        }

        public MembershipResult CreateMembership(CreateMembershipViewModel model)
        {
            var member = _membershipRepository.GetMemberById(model.MemberId);
            if (member == null)
                return MembershipResult.MemberNotFound;

            var plan = _membershipRepository.GetPlanById(model.PlanId);
            if (plan == null)
                return MembershipResult.PlanNotFound;
            if (!plan.IsActive)
                return MembershipResult.PlanInactive;
            if (_membershipRepository.HasMembershipAfter(model.MemberId, model.StartDate))
                return MembershipResult.HasActiveMembership;

            var memberPlan = new MemberPlan
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(plan.DurationDays)
            };

            _membershipRepository.Add(memberPlan);
            _membershipRepository.SaveChanges();
            return MembershipResult.Success;
        }

        public MembershipResult CancelMembership(int memberId)
        {
            var membership = _membershipRepository.GetCurrentMembership(memberId);
            if (membership == null)
                return MembershipResult.NoCurrentMembership;

            // cancel ends the membership now, the row stays for history
            var now = DateTime.Now;
            if (membership.StartDate >= now)
                membership.StartDate = now.AddMinutes(-1);
            membership.EndDate = now;

            _membershipRepository.Update(membership);
            _membershipRepository.SaveChanges();
            return MembershipResult.Success;
        }
    }
}
