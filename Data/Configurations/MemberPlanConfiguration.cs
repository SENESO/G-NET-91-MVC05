using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class MemberPlanConfiguration : IEntityTypeConfiguration<MemberPlan>
    {
        public void Configure(EntityTypeBuilder<MemberPlan> builder)
        {
            builder.HasOne(mp => mp.Member)
                .WithMany(m => m.MemberPlans)
                .HasForeignKey(mp => mp.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(mp => mp.Plan)
                .WithMany(p => p.MemberPlans)
                .HasForeignKey(mp => mp.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_MemberPlan_EndDate_After_StartDate", "[EndDate] > [StartDate]");
            });

            builder.HasData(new MemberPlan
            {
                Id = 1,
                MemberId = 1,
                PlanId = 4,
                StartDate = new DateTime(2026, 12, 1),
                EndDate = new DateTime(2027, 12, 1)
            });
        }
    }
}
