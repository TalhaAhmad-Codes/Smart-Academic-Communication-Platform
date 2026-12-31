using Backend.Features.Academic.Models.CourseAssignments.Responses;
using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Queries.GetCourseAssignments
{
    public sealed class GetCourseAssignmentsQuery
        : BasePagedQuery,
            IRequest<PagedResultDto<CourseAssignmentResponseDto>>
    {
        public Guid? CourseId { get; init; }
        public Guid? FacultyId { get; init; }
        public Guid? SessionId { get; init; }
    }
}
