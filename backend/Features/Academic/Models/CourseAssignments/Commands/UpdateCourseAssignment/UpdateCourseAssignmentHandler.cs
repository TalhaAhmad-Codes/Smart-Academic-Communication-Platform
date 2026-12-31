using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.UpdateCourseAssignment
{
    public sealed class UpdateCourseAssignmentHandler
        : IRequestHandler<UpdateCourseAssignmentCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICourseAssignmentProvider _provider;

        public UpdateCourseAssignmentHandler(
            ApplicationDbContext context,
            ICourseAssignmentProvider provider
        )
        {
            _context = context;
            _provider = provider;
        }

        public async Task<Unit> Handle(
            UpdateCourseAssignmentCommand request,
            CancellationToken cancellationToken
        )
        {
            var courseAssignment = await _provider.GetByIdAsync(request.Id, cancellationToken);

            if (
                courseAssignment.FacultyId != request.FacultyId
                || courseAssignment.CourseId != request.CourseId
            )
            {
                if (
                    await _provider.AlreadyAssignedToFacultyAsync(
                        request.CourseId,
                        request.FacultyId
                    )
                )
                {
                    throw new InvalidOperationException(
                        "This course is already assigned to the specified faculty."
                    );
                }
            }

            courseAssignment.CourseId = request.CourseId;
            courseAssignment.FacultyId = request.FacultyId;
            courseAssignment.SessionId = request.SessionId;
            courseAssignment.MarkUpdated();

            _context.Update(courseAssignment);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
