using Backend.Features.Academic.Models.CourseAssignments.Responses;
using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using Mapster;
using MediatR;

namespace Backend.Features.Academic.Models.CourseAssignments.Commands.CreateCourseAssignment
{
    public sealed class CreateCourseAssignmentHandler
        : IRequestHandler<CreateCourseAssignmentCommand, CourseAssignmentResponseDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICourseAssignmentProvider _provider;

        public CreateCourseAssignmentHandler(
            ApplicationDbContext context,
            ICourseAssignmentProvider provider
        )
        {
            _context = context;
            _provider = provider;
        }

        public async Task<CourseAssignmentResponseDto> Handle(
            CreateCourseAssignmentCommand request,
            CancellationToken cancellationToken
        )
        {
            if (await _provider.AlreadyAssignedToFacultyAsync(request.CourseId, request.FacultyId))
            {
                throw new InvalidOperationException(
                    "This course is already assigned to the specified faculty."
                );
            }

            CourseAssignment courseAssignment = new()
            {
                CourseId = request.CourseId,
                FacultyId = request.FacultyId,
                SessionId = request.SessionId,
            };

            await _context.CourseAssignments.AddAsync(courseAssignment);
            await _context.SaveChangesAsync(cancellationToken);

            return courseAssignment.Adapt<CourseAssignmentResponseDto>();
        }
    }
}
