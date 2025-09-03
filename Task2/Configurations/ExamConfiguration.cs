using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.HasKey(p => p.ExamId);

            builder.Property(p => p.Type)
                .HasConversion<string>()
                .HasColumnType("NVARCHAR(50)")
                .IsRequired();

            builder.HasMany(e => e.ExamResults)
                .WithOne(er => er.Exam)
                .HasForeignKey(er => er.ExamId);
        }
    }
}
