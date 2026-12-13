using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GymManagment.DAL.Models;
using Microsoft.EntityFrameworkCore;
namespace GymManagment.DAL.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(p => p.Description).HasMaxLength(200);
            builder.Property(p => p.Price).HasPrecision(10, 2);
            builder.Property(p=>p.CreatedAt).HasDefaultValueSql("GETDATE()");
        }
    }
}
