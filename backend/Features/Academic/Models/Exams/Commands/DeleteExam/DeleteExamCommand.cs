using Backend.Shared.Common.DTOs;
using MediatR;

namespace Backend.Features.Academic.Models.Exams.Commands.DeleteExam
{
    public sealed class DeleteExamCommand : BaseDto, IRequest<Unit> { }
}
