using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(p => p.DepartmentId);

            builder.Property(p => p.Name)
                .HasColumnType("NVARCHAR(200)")
                .IsRequired();

            builder.HasIndex(p => p.Name)
                .IsUnique();

            builder.Property(p => p.OfficeLocation)
                .HasColumnType("NVARCHAR(100)")
                .IsRequired(false);

            builder.HasOne(d => d.HeadOfDepartment)
                .WithOne(i => i.ManagedDepartment)
                .HasForeignKey<Department>(d => d.HeadOfDepartmentId);

            builder.HasMany(d => d.Instructors)
                .WithOne(i => i.Department)
                .HasForeignKey(i => i.DepartmentId);

            builder.HasMany(d => d.Courses)
                .WithOne(c => c.Department)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
