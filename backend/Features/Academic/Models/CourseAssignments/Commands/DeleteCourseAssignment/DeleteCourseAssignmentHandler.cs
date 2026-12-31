using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.DeleteCourseAssignment
{
    public sealed class DeleteCourseAssignmentHandler
        : IRequestHandler<DeleteCourseAssignmentCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICourseAssignmentProvider _provider;

        public DeleteCourseAssignmentHandler(
            ApplicationDbContext context,
            ICourseAssignmentProvider provider
        )
        {
            _context = context;
            _provider = provider;
        }

        public async Task<Unit> Handle(
            DeleteCourseAssignmentCommand request,
            CancellationToken cancellationToken
        )
        {
            var courseAssignment = await _provider.GetByIdAsync(request.Id, cancellationToken);

            _context.CourseAssignments.Remove(courseAssignment);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
