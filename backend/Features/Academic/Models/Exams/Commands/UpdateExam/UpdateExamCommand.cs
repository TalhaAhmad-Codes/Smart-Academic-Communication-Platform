using Backend.Features.Academic.Models.Exams.Enums;
using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Commands.UpdateExam
{
    public sealed class UpdateExamCommand : BaseDto, IRequest<Unit>
    {
        public ExamType Type { get; init; }
        public int TotalMarks { get; init; }
        public DateTime DateOfConduct { get; init; }
        public string? Description { get; init; }
        public Guid CourseId { get; init; }
        public Guid SessionId { get; init; }
        public Guid FacultyId { get; init; }
    }
}
