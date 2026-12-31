using Backend.Features.Academic.Models.CourseAssignments.Responses;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.CreateCourseAssignment
{
    public sealed class CreateCourseAssignmentCommand : IRequest<CourseAssignmentResponseDto>
    {
        public Guid CourseId { get; init; }
        public Guid FacultyId { get; init; }
        public Guid SessionId { get; init; }
    }
}
