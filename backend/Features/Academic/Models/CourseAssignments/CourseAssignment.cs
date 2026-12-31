using Backend.Features.Academic.Models.Courses;
using Backend.Features.Academic.Models.FacultyMembers;
using Backend.Features.Academic.Models.Sessions;
using Backend.Shared.Common.Entities;

namespace Backend.Features.Academic.Models.CourseAssignments
{
    public sealed class CourseAssignment : BaseEntity
    {
        public Guid CourseId { get; set; }
        public Course Course { get; set; }

        public Guid FacultyId { get; set; }
        public FacultyMember Faculty { get; set; }

        public Guid SessionId { get; set; }
        public Session Session { get; set; }
    }
}
