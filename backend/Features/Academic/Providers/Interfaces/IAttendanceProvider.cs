using Backend.Features.Academic.Models.Attendances;
using Backend.Shared.Providers.Interfaces;

namespace Backend.Features.Academic.Providers.Interfaces
{
    public interface IAttendanceProvider : IGeneralProvider<Attendance>
    {
        Task<bool> HasAlreadyMarkedAsync(
            Guid studentId,
            Guid courseId,
            DateOnly date,
            CancellationToken cancellationToken = default
        );
    }
}
