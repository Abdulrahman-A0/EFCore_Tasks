using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(p => p.CourseId);

            builder.Property(p => p.Title)
                .HasColumnType("NVARCHAR(200)")
                .IsRequired();

            builder.HasMany(c => c.Enrollments)
                .WithOne(e => e.Course)
                .HasForeignKey(e => e.CourseId);

            builder.HasMany(c => c.courseSchedules)
                .WithOne(cs => cs.Course)
                .HasForeignKey(cs => cs.CourseId);

            builder.HasMany(c => c.Assignments)
                .WithOne(a => a.Course)
                .HasForeignKey(a => a.CourseId);

            builder.HasMany(c => c.Exams)
                .WithOne(e => e.Course)
                .HasForeignKey(e => e.CourseId);

            builder.ToTable(t => t.HasCheckConstraint("CK_Credit", "[Credits] > 0"));
        }
    }
}
