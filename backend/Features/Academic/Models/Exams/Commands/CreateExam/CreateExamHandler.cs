using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Extensions;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Commands.CreateExam
{
    public sealed class CreateExamHandler : IRequestHandler<CreateExamCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly IExamProvider _provider;

        public CreateExamHandler(ApplicationDbContext context, IExamProvider provider)
        {
            _context = context;
            _provider = provider;
        }

        public async Task<Unit> Handle(
            CreateExamCommand request,
            CancellationToken cancellationToken
        )
        {
            if (
                await _provider.HasAlreadyConducted(
                    request.CourseId,
                    request.SessionId,
                    request.DateOfConduct.ToDateOnly(),
                    cancellationToken
                )
            )
            {
                throw new InvalidOperationException(
                    "An exam for this course and session has already been conducted on the specified date."
                );
            }

            var exam = new Exam
            {
                Type = request.Type,
                TotalMarks = request.TotalMarks,
                DateOfConduct = request.DateOfConduct,
                Description = request.Description,
                CourseId = request.CourseId,
                SessionId = request.SessionId,
                FacultyId = request.FacultyId,
            };

            await _context.Exams.AddAsync(exam);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
