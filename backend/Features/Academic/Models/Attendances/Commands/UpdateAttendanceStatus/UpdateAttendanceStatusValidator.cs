using Backend.Shared.Extensions;
using FluentValidation;

namespace Backend.Features.Academic.Models.Attendances.Commands.UpdateAttendanceStatus
{
    public sealed class UpdateAttendanceStatusValidator
        : AbstractValidator<UpdateAttendanceStatusCommand>
    {
        public UpdateAttendanceStatusValidator()
        {
            RuleFor(a => a.Id).RequiredId();

            RuleFor(a => a.Status).InEnum();
        }
    }
}
