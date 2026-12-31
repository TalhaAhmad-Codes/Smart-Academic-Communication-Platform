using Backend.Features.Academic.Models.Exams.Enums;
using Backend.Features.Academic.Models.Exams.Responses;
using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Queries.GetExams
{
    public sealed class GetExamsQuery : BasePagedQuery, IRequest<PagedResultDto<ExamResponseDto>>
    {
        public ExamType? Type { get; init; }
        public int? MinTotalMarks { get; init; }
        public int? MaxTotalMarks { get; init; }
        public DateOnly? FromDateOfConduct { get; init; }
        public DateOnly? ToDateOfConduct { get; init; }
        public Guid? CourseId { get; init; }
        public Guid? SessionId { get; init; }
        public Guid? FacultyId { get; init; }
    }
}
