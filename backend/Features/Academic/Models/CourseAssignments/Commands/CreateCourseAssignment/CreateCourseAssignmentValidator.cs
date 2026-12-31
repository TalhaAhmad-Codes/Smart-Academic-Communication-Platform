using Backend.Shared.Extensions;
using FluentValidation;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.CreateCourseAssignment
{
    public sealed class CreateCourseAssignmentValidator
        : AbstractValidator<CreateCourseAssignmentCommand>
    {
        public CreateCourseAssignmentValidator()
        {
            RuleFor(a => a.CourseId).RequiredId("Course");

            RuleFor(a => a.FacultyId).RequiredId("Faculty Member");

            RuleFor(a => a.SessionId).RequiredId("Session");
        }
    }
}
