using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            builder.HasKey(p => p.ExamResultId);

            builder.Property(p => p.Score)
                .HasColumnType("decimal(5,2)")
                .IsRequired();
        }
    }
}
