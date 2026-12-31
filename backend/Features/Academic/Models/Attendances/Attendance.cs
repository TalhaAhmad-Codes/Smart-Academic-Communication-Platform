using Backend.Features.Academic.Models.Attendances.Enums;
using Backend.Features.Academic.Models.Courses;
using Backend.Features.Academic.Models.FacultyMembers;
using Backend.Features.Academic.Models.Students;
using Backend.Shared.Common.Entities;

namespace Backend.Features.Academic.Models.Attendances
{
    public sealed class Attendance : BaseEntity
    {
        public AttendanceStatus Status { get; set; }
        public DateTime DateOfMarking { get; set; }

        public Guid CourseId { get; set; }
        public Course Course { get; set; }

        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public Guid FacultyId { get; set; }
        public FacultyMember Faculty { get; set; }
    }
}
