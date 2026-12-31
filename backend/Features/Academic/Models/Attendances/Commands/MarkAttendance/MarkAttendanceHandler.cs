using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Extensions;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Commands.MarkAttendance
{
    public sealed class MarkAttendanceHandler : IRequestHandler<MarkAttendanceCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly IAttendanceProvider _provider;

        public MarkAttendanceHandler(ApplicationDbContext context, IAttendanceProvider provider)
        {
            _context = context;
            _provider = provider;
        }

        public async Task<Unit> Handle(
            MarkAttendanceCommand request,
            CancellationToken cancellationToken
        )
        {
            if (
                await _provider.HasAlreadyMarkedAsync(
                    request.StudentId,
                    request.CourseId,
                    request.DateOfMarking.ToDateOnly()
                )
            )
            {
                throw new InvalidOperationException(
                    "Attendance has already been marked for this student in the specified course on the given date."
                );
            }

            Attendance attendance = new()
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                FacultyId = request.FacultyId,
                DateOfMarking = request.DateOfMarking,
                Status = request.Status,
            };

            await _context.Attendances.AddAsync(attendance);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
