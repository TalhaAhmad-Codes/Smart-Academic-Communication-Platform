using Backend.Features.Academic.Models.Exams.Responses;
using Backend.Features.Academic.Providers.Interfaces;
using Mapster;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Queries.GetExamById
{
    public sealed class GetExamByIdHandler : IRequestHandler<GetExamByIdQuery, ExamResponseDto>
    {
        private readonly IExamProvider _provider;

        public GetExamByIdHandler(IExamProvider provider)
        {
            _provider = provider;
        }

        public async Task<ExamResponseDto> Handle(
            GetExamByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var exam = await _provider.GetByIdAsync(request.Id, cancellationToken);

            return exam.Adapt<ExamResponseDto>();
        }
    }
}
