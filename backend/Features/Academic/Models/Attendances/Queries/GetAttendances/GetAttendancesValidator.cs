using Backend.Shared.Common.Utilities;
using Backend.Shared.Extensions;
using Backend.Shared.Validators;
using FluentValidation;

namespace Backend.Features.Academic.Models.Attendances.Queries.GetAttendances
{
    public sealed class GetAttendancesValidator : BasePagedValidator<GetAttendancesQuery>
    {
        public GetAttendancesValidator()
            : base()
        {
            RuleFor(a => a.Status!.Value).InEnum().When(a => a.Status.HasValue);

            this.NullablePastOrPresentDateRange(
                a => a.FromDateOfMarking,
                a => a.ToDateOfMarking,
                "Attendance Date"
            );

            RuleFor(a => a.CourseId)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Course Id"))
                .When(a => a.CourseId.HasValue);

            RuleFor(a => a.StudentId)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Student Id"))
                .When(a => a.StudentId.HasValue);

            RuleFor(a => a.FacultyId)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Faculty Id"))
                .When(a => a.FacultyId.HasValue);
        }
    }
}
