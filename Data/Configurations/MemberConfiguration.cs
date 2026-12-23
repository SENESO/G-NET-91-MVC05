using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.Name).HasMaxLength(50).IsRequired();
            builder.Property(m => m.Email).HasMaxLength(100).IsRequired();
            builder.HasIndex(m => m.Email).IsUnique();
            builder.Property(m => m.Phone).HasMaxLength(11).IsRequired();
            builder.HasIndex(m => m.Phone).IsUnique();
            builder.Property(m => m.Photo).HasMaxLength(200);

            builder.OwnsOne(m => m.Address, address =>
            {
                address.Property(a => a.Street).HasMaxLength(100);
                address.Property(a => a.City).HasMaxLength(50);
                address.HasData(
                    new { MemberId = 1, BuildingNumber = (int?)12, Street = "Tahrir Street", City = "Cairo" },
                    new { MemberId = 2, BuildingNumber = (int?)8, Street = "Nile Street", City = "Giza" },
                    new { MemberId = 3, BuildingNumber = (int?)25, Street = "Nasr City", City = "Cairo" }
                );
            });

            builder.HasData(
                new
                {
                    Id = 1, Name = "Omar Adel", Email = "omar.adel@mail.com", Phone = "01098765432",
                    DateOfBirth = new DateTime(1998, 4, 12), Gender = Gender.Male,
                    JoinDate = new DateTime(2026, 12, 1), Photo = (string?)null,
                    CreatedAt = new DateTime(2026, 12, 1), UpdatedAt = (DateTime?)null
                },
                new
                {
                    Id = 2, Name = "Nour Samy", Email = "nour.samy@mail.com", Phone = "01198765432",
                    DateOfBirth = new DateTime(2000, 9, 3), Gender = Gender.Female,
                    JoinDate = new DateTime(2026, 12, 5), Photo = (string?)null,
                    CreatedAt = new DateTime(2026, 12, 5), UpdatedAt = (DateTime?)null
                },
                new
                {
                    Id = 3, Name = "Ahmed Mohamed", Email = "ahmed@example.com", Phone = "01012345678",
                    DateOfBirth = new DateTime(2000, 5, 15), Gender = Gender.Male,
                    JoinDate = new DateTime(2026, 12, 20), Photo = (string?)null,
                    CreatedAt = new DateTime(2026, 12, 20), UpdatedAt = (DateTime?)null
                }
            );

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Member_Email_Format", "[Email] LIKE '%@%.%'");
                t.HasCheckConstraint("CK_Member_Gender_Range", "[Gender] BETWEEN 1 AND 2");
                t.HasCheckConstraint("CK_Member_Phone_Egyptian",
                    "LEN([Phone]) = 11 AND LEFT([Phone], 3) IN ('010', '011', '012', '015')");
            });
        }
    }
}
