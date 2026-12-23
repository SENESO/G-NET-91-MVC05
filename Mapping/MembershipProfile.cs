using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels;

namespace GymManagement.Mapping
{
    public class MembershipProfile : Profile
    {
        public MembershipProfile()
        {
            CreateMap<MemberPlan, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.RemainingDays, opt => opt.MapFrom(src =>
                    src.EndDate > DateTime.Now ? (int)Math.Ceiling((src.EndDate - DateTime.Now).TotalDays) : 0));
        }
    }
}
