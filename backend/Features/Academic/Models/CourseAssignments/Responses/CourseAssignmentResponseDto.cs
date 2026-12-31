using Backend.Shared.Common.DTOs;

namespace Backend.Features.Academic.Models.CourseAssignments.Responses
{
    public sealed class CourseAssignmentResponseDto : BaseResponseDto
    {
        public Guid CourseId { get; init; }
        public Guid FacultyId { get; init; }
        public Guid SessionId { get; init; }
    }
}
