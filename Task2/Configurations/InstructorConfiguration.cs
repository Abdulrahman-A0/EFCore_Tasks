using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(p => p.InstructorId);

            builder.Property(p => p.FullName)
                .HasColumnType("NVARCHAR(200)")
                .IsRequired();

            builder.Property(p => p.Email)
                .HasColumnType("NVARCHAR(150)")
                .IsRequired();

            builder.HasIndex(p => p.Email)
                .IsUnique();

            builder.Property(p => p.Phone)
                .HasColumnType("NVARCHAR(20)")
                .IsRequired(false);

            builder.HasMany(i => i.courseSchedules)
                .WithOne(cs => cs.Instructor)
                .HasForeignKey(cs => cs.InstructorId);
        }
    }
}
