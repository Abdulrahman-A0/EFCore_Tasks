using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(p => p.StudentId);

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

            builder.Property(p => p.Address)
                .HasColumnType("NVARCHAR(300)")
                .IsRequired(false);

            builder.HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId);

            builder.HasMany(s => s.Enrollments)
                .WithOne(e => e.Student)
                .HasForeignKey(e => e.StudentId);

            builder.HasMany(s => s.Submissions)
                .WithOne(sb => sb.Student)
                .HasForeignKey(sb => sb.StudentId);

            builder.HasMany(s => s.ExamsResults)
                .WithOne(er => er.Student)
                .HasForeignKey(er => er.StudentId);

            builder.HasMany(s => s.BookLoans)
                .WithOne(bl => bl.Student)
                .HasForeignKey(bl => bl.StudentId);
        }
    }
}
