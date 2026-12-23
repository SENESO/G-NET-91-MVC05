using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.Description).HasMaxLength(500).IsRequired();

            builder.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Session
                {
                    Id = 1, Description = "Strength basics for beginners", Capacity = 15,
                    StartDate = new DateTime(2027, 1, 5, 10, 0, 0), EndDate = new DateTime(2027, 1, 5, 11, 0, 0),
                    CreatedAt = new DateTime(2026, 12, 20), TrainerId = 1
                },
                new Session
                {
                    Id = 2, Description = "Morning yoga flow", Capacity = 20,
                    StartDate = new DateTime(2027, 1, 6, 8, 0, 0), EndDate = new DateTime(2027, 1, 6, 9, 0, 0),
                    CreatedAt = new DateTime(2026, 12, 20), TrainerId = 2
                },
                new Session
                {
                    Id = 3, Description = "CrossFit conditioning", Capacity = 12,
                    StartDate = new DateTime(2026, 12, 10, 18, 0, 0), EndDate = new DateTime(2026, 12, 10, 19, 0, 0),
                    CreatedAt = new DateTime(2026, 12, 1), TrainerId = 3
                }
            );

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Session_Capacity_Range", "[Capacity] BETWEEN 1 AND 25");
                t.HasCheckConstraint("CK_Session_EndDate_After_StartDate", "[EndDate] > [StartDate]");
            });
        }
    }
}
