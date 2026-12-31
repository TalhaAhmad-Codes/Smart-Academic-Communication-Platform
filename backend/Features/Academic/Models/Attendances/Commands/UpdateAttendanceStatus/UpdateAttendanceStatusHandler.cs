using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Extensions;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Commands.UpdateAttendanceStatus
{
    public sealed class UpdateAttendanceStatusHandler
        : IRequestHandler<UpdateAttendanceStatusCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly IAttendanceProvider _provider;

        public UpdateAttendanceStatusHandler(
            ApplicationDbContext context,
            IAttendanceProvider provider
        )
        {
            _context = context;
            _provider = provider;
        }

        public async Task<Unit> Handle(
            UpdateAttendanceStatusCommand request,
            CancellationToken cancellationToken
        )
        {
            var attendance = await _provider.GetByIdAsync(request.Id, cancellationToken);

            if (DateTime.UtcNow.ToDateOnly() != attendance.DateOfMarking.ToDateOnly())
            {
                throw new InvalidOperationException(
                    "Attendance status can only be updated on the same day it was marked."
                );
            }

            attendance.Status = request.Status;
            attendance.MarkUpdated();
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
