using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.DeleteCourseAssignment
{
    public sealed class DeleteCourseAssignmentCommand : BaseDto, IRequest<Unit> { }
}
