using Backend.Features.Academic.Models.Attendances.Enums;
using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Commands.UpdateAttendanceStatus
{
    public sealed class UpdateAttendanceStatusCommand : BaseDto, IRequest<Unit>
    {
        public AttendanceStatus Status { get; init; }
    }
}
