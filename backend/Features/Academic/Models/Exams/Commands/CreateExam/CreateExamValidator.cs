using Backend.Shared.Common.Utilities;
using Backend.Shared.Extensions;
using FluentValidation;

namespace Backend.Features.Academic.Models.Exams.Commands.CreateExam
{
    public sealed class CreateExamValidator : AbstractValidator<CreateExamCommand>
    {
        public CreateExamValidator()
        {
            RuleFor(e => e.Type).InEnum();

            RuleFor(e => e.TotalMarks)
                .GreaterThan(0)
                .WithMessage(Message.ZeroOrLess("Total Marks"));

            RuleFor(e => e.DateOfConduct.ToDateOnly()).MustPresentOrFutureDate("Date of Conduct");

            RuleFor(e => e.Description)
                .StringMinMax("Description", MinValue.Description, MaxValue.Description)
                .When(e => e.Description is not null);

            RuleFor(e => e.CourseId).RequiredId("Course");
            RuleFor(e => e.SessionId).RequiredId("Session");
            RuleFor(e => e.FacultyId).RequiredId("Faculty");
        }
    }
}
