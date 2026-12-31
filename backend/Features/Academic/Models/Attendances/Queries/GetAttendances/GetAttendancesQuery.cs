using Backend.Features.Academic.Models.Attendances.Enums;
using Backend.Features.Academic.Models.Attendances.Responses;
using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Queries.GetAttendances
{
    public sealed class GetAttendancesQuery
        : BasePagedQuery,
            IRequest<PagedResultDto<AttendanceResponseDto>>
    {
        public AttendanceStatus? Status { get; init; }
        public DateOnly? FromDateOfMarking { get; init; }
        public DateOnly? ToDateOfMarking { get; init; }
        public Guid? CourseId { get; init; }
        public Guid? StudentId { get; init; }
        public Guid? FacultyId { get; init; }
    }
}
