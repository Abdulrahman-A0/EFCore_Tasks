using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(p => p.BookId);

            builder.Property(p => p.Title)
                .HasColumnType("NVARCHAR(200)")
                .IsRequired();

            builder.Property(p => p.Author)
                .HasColumnType("NVARCHAR(200)")
                .IsRequired();

            builder.Property(p => p.ISBN)
                .HasColumnType("NVARCHAR(20)")
                .IsRequired();

            builder.HasIndex(p => p.ISBN)
                .IsUnique();

            builder.HasMany(b => b.Loans)
                .WithOne(bl => bl.Book)
                .HasForeignKey(bl => bl.BookId);
        }
    }
}
