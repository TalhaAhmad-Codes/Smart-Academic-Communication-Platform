using Backend.Shared.Validators;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.DeleteCourseAssignment
{
    public sealed class DeleteCourseAssignmentValidator
        : BaseValidator<DeleteCourseAssignmentCommand>
    {
        public DeleteCourseAssignmentValidator()
            : base() { }
    }
}
