using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Commands.DeleteExam
{
    public sealed class DeleteExamHandler : IRequestHandler<DeleteExamCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly IExamProvider _provider;

        public DeleteExamHandler(ApplicationDbContext context, IExamProvider provider)
        {
            _context = context;
            _provider = provider;
        }

        public async Task<Unit> Handle(
            DeleteExamCommand request,
            CancellationToken cancellationToken
        )
        {
            var exam = await _provider.GetByIdAsync(request.Id, cancellationToken);

            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
