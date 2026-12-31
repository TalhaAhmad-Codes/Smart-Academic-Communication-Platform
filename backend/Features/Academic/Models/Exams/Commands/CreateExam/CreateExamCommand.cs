using Backend.Features.Academic.Models.Exams.Enums;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Commands.CreateExam
{
    public sealed class CreateExamCommand : IRequest<Unit>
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
