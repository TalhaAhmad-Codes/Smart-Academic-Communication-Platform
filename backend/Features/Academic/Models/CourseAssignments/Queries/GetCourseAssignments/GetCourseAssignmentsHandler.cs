using Backend.Features.Academic.Models.CourseAssignments.Responses;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Common.DTOs;
using Backend.Shared.Extensions;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Features.Academic.Models.CourseAssignments.Queries.GetCourseAssignments
{
    public sealed class GetCourseAssignmentsHandler
        : IRequestHandler<GetCourseAssignmentsQuery, PagedResultDto<CourseAssignmentResponseDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetCourseAssignmentsHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<CourseAssignmentResponseDto>> Handle(
            GetCourseAssignmentsQuery request,
            CancellationToken cancellationToken
        )
        {
            var query = _context.CourseAssignments.AsNoTracking();

            if (request.CourseId.HasValue)
                query = query.Where(a => a.CourseId == request.CourseId);

            if (request.FacultyId.HasValue)
                query = query.Where(a => a.FacultyId == request.FacultyId);

            if (request.SessionId.HasValue)
                query = query.Where(a => a.SessionId == request.SessionId);

            var result = await query
                .ProjectToType<CourseAssignmentResponseDto>()
                .ToPagedResultAsync(request.PageNumber, request.PageSize, cancellationToken);

            return result;
        }
    }
}
