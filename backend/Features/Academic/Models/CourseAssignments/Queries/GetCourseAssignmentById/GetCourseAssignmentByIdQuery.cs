using Backend.Features.Academic.Models.CourseAssignments.Responses;
using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Queries.GetCourseAssignmentById
{
    public sealed class GetCourseAssignmentByIdQuery
        : BaseDto,
            IRequest<CourseAssignmentResponseDto> { }
}
