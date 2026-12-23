using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(t => t.Name).HasMaxLength(50).IsRequired();
            builder.Property(t => t.Email).HasMaxLength(100).IsRequired();
            builder.HasIndex(t => t.Email).IsUnique();
            builder.Property(t => t.Phone).HasMaxLength(11).IsRequired();
            builder.HasIndex(t => t.Phone).IsUnique();
            builder.Property(t => t.Speciality).IsRequired();

            builder.OwnsOne(t => t.Address, address =>
            {
                address.Property(a => a.Street).HasMaxLength(100);
                address.Property(a => a.City).HasMaxLength(50);

                address.HasData(
                    new { TrainerId = 1, BuildingNumber = (int?)12, Street = "Tahrir", City = "Giza" },
                    new { TrainerId = 2, BuildingNumber = (int?)45, Street = "Abbas El Akkad", City = "Cairo" },
                    new { TrainerId = 3, BuildingNumber = (int?)8, Street = "Road 9", City = "Cairo" },
                    new { TrainerId = 4, BuildingNumber = (int?)22, Street = "El Merghany", City = "Cairo" },
                    new { TrainerId = 5, BuildingNumber = (int?)5, Street = "Syria", City = "Giza" },
                    new { TrainerId = 6, BuildingNumber = (int?)17, Street = "Fouad", City = "Alexandria" }
                );
            });

            builder.HasData(
                new
                {
                    Id = 1,
                    Name = "Ahmed Ali",
                    Email = "ahmed.ali@gym.com",
                    Phone = "01012345678",
                    DateOfBirth = new DateTime(1990, 3, 14),
                    Gender = Gender.Male,
                    HireDate = new DateTime(2023, 2, 1),
                    Speciality = TrainerSpeciality.StrengthTraining,
                    CreatedAt = new DateTime(2023, 2, 1),
                    UpdatedAt = (DateTime?)null
                },
                new
                {
                    Id = 2,
                    Name = "Sara Mahmoud",
                    Email = "sara.mahmoud@gym.com",
                    Phone = "01123456789",
                    DateOfBirth = new DateTime(1995, 8, 20),
                    Gender = Gender.Female,
                    HireDate = new DateTime(2021, 3, 1),
                    Speciality = TrainerSpeciality.Yoga,
                    CreatedAt = new DateTime(2021, 3, 1),
                    UpdatedAt = (DateTime?)null
                },
                new
                {
                    Id = 3,
                    Name = "Omar Hassan",
                    Email = "omar.hassan@gym.com",
                    Phone = "01234567890",
                    DateOfBirth = new DateTime(1988, 11, 2),
                    Gender = Gender.Male,
                    HireDate = new DateTime(2019, 6, 10),
                    Speciality = TrainerSpeciality.CrossFit,
                    CreatedAt = new DateTime(2019, 6, 10),
                    UpdatedAt = (DateTime?)null
                },
                new
                {
                    Id = 4,
                    Name = "Mona Khaled",
                    Email = "mona.khaled@gym.com",
                    Phone = "01098765432",
                    DateOfBirth = new DateTime(1992, 4, 18),
                    Gender = Gender.Female,
                    HireDate = new DateTime(2020, 9, 15),
                    Speciality = TrainerSpeciality.Pilates,
                    CreatedAt = new DateTime(2020, 9, 15),
                    UpdatedAt = (DateTime?)null
                },
                new
                {
                    Id = 5,
                    Name = "Youssef Samir",
                    Email = "youssef.samir@gym.com",
                    Phone = "01187654321",
                    DateOfBirth = new DateTime(1994, 1, 25),
                    Gender = Gender.Male,
                    HireDate = new DateTime(2022, 5, 1),
                    Speciality = TrainerSpeciality.Boxing,
                    CreatedAt = new DateTime(2022, 5, 1),
                    UpdatedAt = (DateTime?)null
                },
                new
                {
                    Id = 6,
                    Name = "Nour Elsayed",
                    Email = "nour.elsayed@gym.com",
                    Phone = "01276543210",
                    DateOfBirth = new DateTime(1997, 6, 30),
                    Gender = Gender.Female,
                    HireDate = new DateTime(2023, 8, 20),
                    Speciality = TrainerSpeciality.Cardio,
                    CreatedAt = new DateTime(2023, 8, 20),
                    UpdatedAt = (DateTime?)null
                }
            );

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Trainer_Email_Format", "[Email] LIKE '%@%.%'");
                t.HasCheckConstraint("CK_Trainer_Phone_Egyptian",
                    "LEN([Phone]) = 11 AND LEFT([Phone], 3) IN ('010', '011', '012', '015')");
                t.HasCheckConstraint("CK_Trainer_Gender_Range", "[Gender] BETWEEN 1 AND 2");
                t.HasCheckConstraint("CK_Trainer_Speciality_Range", "[Speciality] BETWEEN 0 AND 6");
            });
        }
    }
}
