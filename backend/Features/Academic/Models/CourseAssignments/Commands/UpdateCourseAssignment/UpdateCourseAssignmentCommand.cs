using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.UpdateCourseAssignment
{
    public sealed class UpdateCourseAssignmentCommand : BaseDto, IRequest<Unit>
    {
        public Guid CourseId { get; init; }
        public Guid FacultyId { get; init; }
        public Guid SessionId { get; init; }
    }
}
