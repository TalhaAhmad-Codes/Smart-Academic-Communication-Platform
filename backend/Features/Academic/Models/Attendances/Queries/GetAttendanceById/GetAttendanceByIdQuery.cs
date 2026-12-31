using Backend.Features.Academic.Models.Attendances.Responses;
using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Queries.GetAttendanceById
{
    public sealed class GetAttendanceByIdQuery : BaseDto, IRequest<AttendanceResponseDto> { }
}
