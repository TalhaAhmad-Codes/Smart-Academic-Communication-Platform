using Backend.Shared.Common.Utilities;
using Backend.Shared.Extensions;
using FluentValidation;

namespace Backend.Features.Academic.Models.Attendances.Commands.MarkAttendance
{
    public sealed class MarkAttendanceValidator : AbstractValidator<MarkAttendanceCommand>
    {
        public MarkAttendanceValidator()
        {
            RuleFor(a => a.Status).InEnum();

            RuleFor(a => a.DateOfMarking.ToDateOnly())
                .Equal(DateTime.UtcNow.ToDateOnly())
                .WithMessage(Message.MustPresentDate("Date of Marking"));

            RuleFor(a => a.CourseId).RequiredId("Course");

            RuleFor(a => a.FacultyId).RequiredId("Faculty");

            RuleFor(a => a.StudentId).RequiredId("Student");
        }
    }
}
