using Backend.Features.Academic.Models.Exams;
using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Extensions;
using Backend.Shared.Providers;
using Microsoft.EntityFrameworkCore;

namespace Backend.Features.Academic.Providers
{
    public sealed class ExamProvider : GeneralProvider<Exam>, IExamProvider
    {
        public ExamProvider(ApplicationDbContext context)
            : base(context) { }

        public async Task<bool> HasAlreadyConducted(
            Guid courseId,
            Guid sessionId,
            DateOnly dateOfConduct,
            CancellationToken cancellationToken = default
        ) =>
            await _context.Exams.AnyAsync(
                e =>
                    e.CourseId == courseId
                    && e.SessionId == sessionId
                    && e.DateOfConduct.ToDateOnly() == dateOfConduct,
                cancellationToken
            );
    }
}
