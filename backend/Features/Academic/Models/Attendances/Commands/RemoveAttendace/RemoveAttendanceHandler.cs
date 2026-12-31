using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Commands.RemoveAttendace
{
    public sealed class RemoveAttendanceHandler : IRequestHandler<RemoveAttendanceCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly IAttendanceProvider _provider;

        public RemoveAttendanceHandler(ApplicationDbContext context, IAttendanceProvider provider)
        {
            _context = context;
            _provider = provider;
        }

        public async Task<Unit> Handle(
            RemoveAttendanceCommand request,
            CancellationToken cancellationToken
        )
        {
            var attendance = await _provider.GetByIdAsync(request.Id, cancellationToken);

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
