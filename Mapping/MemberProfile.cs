using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels;

namespace GymManagement.Mapping
{
    public class MemberProfile : Profile
    {
        public MemberProfile()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("dd/MM/yyyy")))
                .ForMember(dest => dest.JoinDate, opt => opt.MapFrom(src => src.JoinDate.ToString("dd/MM/yyyy")))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    src.Address == null ? string.Empty :
                    $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}".Trim(' ', '-')))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src =>
                    src.MemberPlans.OrderByDescending(mp => mp.EndDate).Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStatus, opt => opt.MapFrom(src =>
                    src.MemberPlans.OrderByDescending(mp => mp.EndDate).Select(mp => mp.Status).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src =>
                    src.MemberPlans.OrderByDescending(mp => mp.EndDate).Select(mp => mp.StartDate.ToString("dd/MM/yyyy")).FirstOrDefault()))
                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src =>
                    src.MemberPlans.OrderByDescending(mp => mp.EndDate).Select(mp => mp.EndDate.ToString("dd/MM/yyyy")).FirstOrDefault()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.JoinDate, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.MemberPlans, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore())
                .ForMember(dest => dest.Gender, opt => opt.Ignore())
                .ForMember(dest => dest.JoinDate, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.MemberPlans, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));
        }
    }
}
