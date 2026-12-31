using Backend.Features.Academic.Models.Exams.Responses;
using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Queries.GetExamById
{
    public sealed class GetExamByIdQuery : BaseDto, IRequest<ExamResponseDto> { }
}
