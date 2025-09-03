using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(p => p.EnrollmentId);

            builder.Property(p => p.Grade)
                .HasColumnType("decimal(5,2)")
                .IsRequired(false);

            builder.HasIndex(p => new { p.StudentId, p.CourseId })
                .IsUnique();

        }
    }
}
