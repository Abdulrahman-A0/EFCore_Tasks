using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class CourseScheduleConfiguration : IEntityTypeConfiguration<CourseSchedule>
    {
        public void Configure(EntityTypeBuilder<CourseSchedule> builder)
        {
            builder.HasKey(p => p.ScheduleId);

            builder.Property(p => p.DayOfWeek)
                .HasColumnType("NVARCHAR(20)")
                .IsRequired();
        }
    }
}
