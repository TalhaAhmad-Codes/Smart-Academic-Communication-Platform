using Backend.Features.Academic.Models.Attendances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Features.Academic.Configurations
{
    public sealed class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder
                .HasIndex(a => new
                {
                    a.CourseId,
                    a.StudentId,
                    a.DateOfMarking,
                })
                .IsUnique();

            builder
                .HasOne(a => a.Course)
                .WithMany(c => c.Attendances)
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(a => a.Faculty)
                .WithMany(f => f.Attendances)
                .HasForeignKey(a => a.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
