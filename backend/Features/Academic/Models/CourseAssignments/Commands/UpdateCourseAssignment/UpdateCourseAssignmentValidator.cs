using Backend.Shared.Extensions;
using Backend.Shared.Validators;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.UpdateCourseAssignment
{
    public sealed class UpdateCourseAssignmentValidator
        : BaseValidator<UpdateCourseAssignmentCommand>
    {
        public UpdateCourseAssignmentValidator()
            : base()
        {
            RuleFor(a => a.CourseId).RequiredId("Course");

            RuleFor(a => a.FacultyId).RequiredId("Faculty Member");

            RuleFor(a => a.SessionId).RequiredId("Session");
        }
    }
}
