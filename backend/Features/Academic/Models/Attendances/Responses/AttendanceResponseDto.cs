using Backend.Features.Academic.Models.Attendances.Enums;
using Backend.Shared.Common.DTOs;

namespace Backend.Features.Academic.Models.Attendances.Responses
{
    public sealed class AttendanceResponseDto : BaseResponseDto
    {
        public AttendanceStatus Status { get; init; }
        public DateTime DateOfMarking { get; init; }
        public Guid CourseId { get; init; }
        public Guid StudentId { get; init; }
        public Guid FacultyId { get; init; }
    }
}
