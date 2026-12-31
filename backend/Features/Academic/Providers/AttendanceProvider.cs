using Backend.Features.Academic.Models.Attendances;
using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Extensions;
using Backend.Shared.Providers;
using Microsoft.EntityFrameworkCore;

namespace Backend.Features.Academic.Providers
{
    public sealed class AttendanceProvider : GeneralProvider<Attendance>, IAttendanceProvider
    {
        public AttendanceProvider(ApplicationDbContext context)
            : base(context) { }

        public async Task<bool> HasAlreadyMarkedAsync(
            Guid studentId,
            Guid courseId,
            DateOnly date,
            CancellationToken cancellationToken = default
        ) =>
            await _dbSet.AnyAsync(a =>
                a.StudentId == studentId
                && a.CourseId == courseId
                && a.DateOfMarking.ToDateOnly() == date
            );
    }
}
