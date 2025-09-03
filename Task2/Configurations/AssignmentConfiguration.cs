using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
    {
        public void Configure(EntityTypeBuilder<Assignment> builder)
        {
            builder.HasKey(p => p.AssignmentId);

            builder.Property(p => p.Title)
                .HasColumnType("NVARCHAR(200)")
                .IsRequired();

            builder.Property(p => p.Description)
                .HasColumnType("NVARCHAR(MAX)")
                .IsRequired(false);

            builder.HasMany(a => a.Submissions)
                .WithOne(s => s.Assignment)
                .HasForeignKey(s => s.AssignmentId);
        }
    }
}
