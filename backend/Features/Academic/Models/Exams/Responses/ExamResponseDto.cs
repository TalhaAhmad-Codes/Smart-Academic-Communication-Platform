using Backend.Features.Academic.Models.Exams.Enums;
using Backend.Shared.Common.DTOs;

namespace Backend.Features.Academic.Models.Exams.Responses
{
    public sealed class ExamResponseDto : BaseResponseDto
    {
        public ExamType Type { get; init; }
        public int TotalMarks { get; init; }
        public DateTime DateOfConduct { get; init; }
        public bool IsActive { get; init; }
        public string? Description { get; init; }
        public Guid CourseId { get; init; }
        public Guid SessionId { get; init; }
        public Guid FacultyId { get; init; }
    }
}
