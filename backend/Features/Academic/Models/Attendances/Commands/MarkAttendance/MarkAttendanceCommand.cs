using Backend.Features.Academic.Models.Attendances.Enums;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Commands.MarkAttendance
{
    public sealed class MarkAttendanceCommand : IRequest<Unit>
    {
        public AttendanceStatus Status { get; init; }
        public DateTime DateOfMarking { get; init; }
        public Guid CourseId { get; init; }
        public Guid StudentId { get; init; }
        public Guid FacultyId { get; init; }
    }
}
