using Backend.Features.Academic.Models.CourseAssignments.Responses;
using Backend.Features.Academic.Providers.Interfaces;
using Mapster;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Queries.GetCourseAssignmentById
{
    public sealed class GetCourseAssignmentByIdHandler
        : IRequestHandler<GetCourseAssignmentByIdQuery, CourseAssignmentResponseDto>
    {
        private readonly ICourseAssignmentProvider _provider;

        public GetCourseAssignmentByIdHandler(ICourseAssignmentProvider provider)
        {
            _provider = provider;
        }

        public async Task<CourseAssignmentResponseDto> Handle(
            GetCourseAssignmentByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var courseAssignment = await _provider.GetByIdAsync(request.Id, cancellationToken);

            return courseAssignment.Adapt<CourseAssignmentResponseDto>();
        }
    }
}
