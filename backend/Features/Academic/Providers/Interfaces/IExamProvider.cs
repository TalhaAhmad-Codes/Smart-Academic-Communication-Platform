using Backend.Features.Academic.Models.Exams;
using Backend.Shared.Providers.Interfaces;

namespace Backend.Features.Academic.Providers.Interfaces
{
    public interface IExamProvider : IGeneralProvider<Exam>
    {
        Task<bool> HasAlreadyConducted(
            Guid courseId,
            Guid sessionId,
            DateOnly dateOfConduct,
            CancellationToken cancellationToken = default
        );
    }
}
