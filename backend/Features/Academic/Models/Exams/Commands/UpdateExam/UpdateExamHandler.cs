using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Extensions;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Commands.UpdateExam
{
    public sealed class UpdateExamHandler : IRequestHandler<UpdateExamCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly IExamProvider _provider;

        public UpdateExamHandler(ApplicationDbContext context, IExamProvider provider)
        {
            _context = context;
            _provider = provider;
        }

        public async Task<Unit> Handle(
            UpdateExamCommand request,
            CancellationToken cancellationToken
        )
        {
            var exam = await _provider.GetByIdAsync(request.Id, cancellationToken);

            if (
                exam.CourseId != request.CourseId
                || exam.SessionId != request.SessionId
                || exam.DateOfConduct.ToDateOnly() != request.DateOfConduct.ToDateOnly()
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
            }

            exam.Type = request.Type;
            exam.TotalMarks = request.TotalMarks;
            exam.DateOfConduct = request.DateOfConduct;
            exam.Description = request.Description;
            exam.CourseId = request.CourseId;
            exam.SessionId = request.SessionId;
            exam.FacultyId = request.FacultyId;
            exam.MarkUpdated();

            _context.Exams.Update(exam);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
