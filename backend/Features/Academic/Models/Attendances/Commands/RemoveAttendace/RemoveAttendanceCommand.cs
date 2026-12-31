using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Commands.RemoveAttendace
{
    public sealed class RemoveAttendanceCommand : BaseDto, IRequest<Unit> { }
}
