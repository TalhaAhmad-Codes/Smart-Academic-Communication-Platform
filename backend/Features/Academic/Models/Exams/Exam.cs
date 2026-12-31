using Backend.Features.Academic.Models.Courses;
using Backend.Features.Academic.Models.Exams.Enums;
using Backend.Features.Academic.Models.FacultyMembers;
using Backend.Features.Academic.Models.Sessions;
using Backend.Shared.Common.Entities;

namespace Backend.Features.Academic.Models.Exams
{
    public sealed class Exam : BaseEntity
    {
        public ExamType Type { get; set; }
        public int TotalMarks { get; set; }
        public DateTime DateOfConduct { get; set; }
        public bool IsActive => DateOfConduct >= DateTime.UtcNow;
        public string? Description { get; set; }

        public Guid CourseId { get; set; }
        public Course Course { get; set; }

        public Guid SessionId { get; set; }
        public Session Session { get; set; }

        public Guid FacultyId { get; set; }
        public FacultyMember Faculty { get; set; }
    }
}
