using Backend.Features.Academic.Models.CourseAssignments;
using Backend.Features.Academic.Models.CourseEnrollments;
using Backend.Features.Academic.Models.Exams;
using Backend.Shared.Common.Entities;

namespace Backend.Features.Academic.Models.Sessions
{
    public sealed class Session : BaseEntity
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool IsExpired => EndDate <= DateOnly.FromDateTime(DateTime.UtcNow);

        public ICollection<CourseEnrollment> CourseEnrollments { get; set; }
        public ICollection<CourseAssignment> CourseAssignments { get; set; }
        public ICollection<Exam> Exams { get; set; }
    }
}
