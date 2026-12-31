using Backend.Features.Academic.Models.Attendances;
using Backend.Features.Academic.Models.CourseAssignments;
using Backend.Features.Academic.Models.CourseEnrollments;
using Backend.Features.Academic.Models.Degrees;
using Backend.Features.Academic.Models.Exams;
using Backend.Shared.Common.Entities;

namespace Backend.Features.Academic.Models.Courses
{
    public sealed class Course : BaseEntity
    {
        public string Title { get; set; }
        public string? Code { get; set; }
        public int Semester { get; set; }
        public int? CreditHours { get; set; }

        public Guid DegreeId { get; set; }
        public Degree Degree { get; set; }

        public ICollection<CourseEnrollment> CourseEnrollments { get; set; }
        public ICollection<CourseAssignment> CourseAssignments { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
        public ICollection<Exam> Exams { get; set; }
    }
}
