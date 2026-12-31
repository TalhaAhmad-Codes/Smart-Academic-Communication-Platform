using Backend.Features.Academic.Models.Exams;
using Backend.Shared.Common.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Features.Academic.Configurations
{
    public sealed class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.Property(e => e.Description).HasMaxLength(MaxValue.Description);

            builder
                .HasIndex(e => new
                {
                    e.CourseId,
                    e.SessionId,
                    e.DateOfConduct,
                })
                .IsUnique();

            builder
                .HasOne(e => e.Faculty)
                .WithMany(f => f.Exams)
                .HasForeignKey(e => e.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
