using Backend.Features.Academic.Models.CourseAssignments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Features.Academic.Configurations
{
    public sealed class CourseAssignmentConfiguration : IEntityTypeConfiguration<CourseAssignment>
    {
        public void Configure(EntityTypeBuilder<CourseAssignment> builder)
        {
            // Unique Constraints
            builder.HasIndex(a => new { a.CourseId, a.FacultyId }).IsUnique();

            // Relationships
            builder
                .HasOne(a => a.Course)
                .WithMany(c => c.CourseAssignments)
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(a => a.Faculty)
                .WithMany(f => f.CourseAssignments)
                .HasForeignKey(a => a.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(a => a.Session)
                .WithMany(s => s.CourseAssignments)
                .HasForeignKey(a => a.SessionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
