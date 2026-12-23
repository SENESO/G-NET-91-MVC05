using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels;

namespace GymManagement.Mapping
{
    public class TrainerProfile : Profile
    {
        public TrainerProfile()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Initials, opt => opt.MapFrom(src => GetInitials(src.Name)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    src.Address == null ? string.Empty :
                    $"{src.Address.BuildingNumber} {src.Address.Street}, {src.Address.City}".Trim(' ', ',')))
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => GetSpecialityName(src.Speciality)));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("dd/MM/yyyy")))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToString("dd/MM/yyyy")))
                .ForMember(dest => dest.Initials, opt => opt.MapFrom(src => GetInitials(src.Name)))
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => GetSpecialityName(src.Speciality)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    src.Address == null ? string.Empty :
                    $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}".Trim(' ', '-')));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.HireDate, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Sessions, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore())
                .ForMember(dest => dest.Gender, opt => opt.Ignore())
                .ForMember(dest => dest.HireDate, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Sessions, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));
        }

        private static string GetInitials(string name)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 0 ? string.Empty :
                string.Concat(parts.Take(2).Select(p => char.ToUpper(p[0])));
        }

        private static string GetSpecialityName(TrainerSpeciality speciality)
        {
            return speciality switch
            {
                TrainerSpeciality.GeneralFitness => "General Fitness",
                TrainerSpeciality.StrengthTraining => "Strength Training",
                _ => speciality.ToString()
            };
        }
    }
}
