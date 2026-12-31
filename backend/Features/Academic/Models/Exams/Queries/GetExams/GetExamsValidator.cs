using Backend.Shared.Common.Utilities;
using Backend.Shared.Extensions;
using Backend.Shared.Validators;
using FluentValidation;

namespace Backend.Features.Academic.Models.Exams.Queries.GetExams
{
    public sealed class GetExamsValidator : BasePagedValidator<GetExamsQuery>
    {
        public GetExamsValidator()
            : base()
        {
            RuleFor(e => e.Type!.Value).InEnum().When(e => e.Type.HasValue);

            this.NullablePositiveInclusiveRange(
                e => e.MinTotalMarks,
                e => e.MaxTotalMarks,
                "Total Marks"
            );

            this.NullablePastOrPresentDateRange(
                e => e.FromDateOfConduct,
                e => e.ToDateOfConduct,
                "Exam Date"
            );

            RuleFor(e => e.CourseId)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Course Id"))
                .When(e => e.CourseId.HasValue);

            RuleFor(e => e.SessionId)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Session Id"))
                .When(e => e.SessionId.HasValue);

            RuleFor(e => e.FacultyId)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Faculty Id"))
                .When(e => e.FacultyId.HasValue);
        }
    }
}
