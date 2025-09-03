using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task2.Data.Models;

namespace Task2.Configurations
{
    public class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
    {
        public void Configure(EntityTypeBuilder<Classroom> builder)
        {
            builder.HasKey(p => p.ClassroomId);

            builder.Property(p => p.Building)
                .HasColumnType("NVARCHAR(100)")
                .IsRequired();

            builder.Property(p => p.RoomNumber)
                .HasColumnType("NVARCHAR(50)")
                .IsRequired();

            builder.HasMany(cr => cr.courseSchedules)
                .WithOne(cs => cs.Classroom)
                .HasForeignKey(cs => cs.ClassRoomId);

            builder.ToTable(t => t.HasCheckConstraint("CK_Capacity", "[Capacity] > 0"));

        }
    }
}
