using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class LibraryConfiguration : IEntityTypeConfiguration<Library>
    {
        public void Configure(EntityTypeBuilder<Library> builder)
        {
            builder.HasKey(p => p.LibraryId);

            builder.Property(p => p.Name)
                .HasColumnType("NVARCHAR(200)")
                .IsRequired();

            builder.Property(p => p.Location)
                .HasColumnType("NVARCHAR(200)")
                .IsRequired();

            builder.HasMany(l => l.Books)
                .WithOne(b => b.Library)
                .HasForeignKey(b => b.LibraryId);
        }
    }
}
