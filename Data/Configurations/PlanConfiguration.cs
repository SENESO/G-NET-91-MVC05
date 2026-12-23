using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(500).IsRequired();
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");

            builder.HasData(
                new Plan { Id = 1, Name = "Basic Monthly", PlanType = PlanType.Monthly, Description = "Full gym floor access during staffed hours.", DurationDays = 30, Price = 700, IsActive = true },
                new Plan { Id = 2, Name = "Standard Quarterly", PlanType = PlanType.Quarterly, Description = "Gym floor + group classes, one free PT session.", DurationDays = 90, Price = 1800, IsActive = true },
                new Plan { Id = 3, Name = "Premium Half-Year", PlanType = PlanType.HalfYearly, Description = "Unlimited classes, locker and a monthly body scan.", DurationDays = 180, Price = 3200, IsActive = true },
                new Plan { Id = 4, Name = "Annual Elite", PlanType = PlanType.Annual, Description = "Everything included, 4 PT sessions and guest passes.", DurationDays = 365, Price = 5500, IsActive = true },
                new Plan { Id = 5, Name = "Student Monthly", PlanType = PlanType.Monthly, Description = "Off-peak access for students with a valid ID.", DurationDays = 30, Price = 450, IsActive = false }
            );

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Plan_DurationDays_Range", "[DurationDays] BETWEEN 1 AND 365");
                t.HasCheckConstraint("CK_Plan_Price_Positive", "[Price] > 0");
                t.HasCheckConstraint("CK_Plan_PlanType_Range", "[PlanType] BETWEEN 1 AND 4");
            });
        }
    }
}
