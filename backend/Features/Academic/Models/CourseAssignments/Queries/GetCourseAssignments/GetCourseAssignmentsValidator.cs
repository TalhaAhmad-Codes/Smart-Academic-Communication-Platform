using Backend.Shared.Common.Utilities;
using Backend.Shared.Validators;
using FluentValidation;

namespace Backend.Features.Academic.Models.CourseAssignments.Queries.GetCourseAssignments
{
    public sealed class GetCourseAssignmentsValidator
        : BasePagedValidator<GetCourseAssignmentsQuery>
    {
        public GetCourseAssignmentsValidator()
            : base()
        {
            RuleFor(a => a.CourseId!.Value)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Course"))
                .When(a => a.CourseId.HasValue);

            RuleFor(a => a.FacultyId!.Value)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Faculty"))
                .When(a => a.FacultyId.HasValue);

            RuleFor(a => a.SessionId!.Value)
                .NotEmpty()
                .WithMessage(Message.NotEmpty("Session"))
                .When(a => a.SessionId.HasValue);
        }
    }
}
