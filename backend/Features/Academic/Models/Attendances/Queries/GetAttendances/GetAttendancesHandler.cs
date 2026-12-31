using Backend.Features.Academic.Models.Attendances.Responses;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Common.DTOs;
using Backend.Shared.Extensions;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Features.Academic.Models.Attendances.Queries.GetAttendances
{
    public sealed class GetAttendancesHandler
        : IRequestHandler<GetAttendancesQuery, PagedResultDto<AttendanceResponseDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetAttendancesHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<AttendanceResponseDto>> Handle(
            GetAttendancesQuery request,
            CancellationToken cancellationToken
        )
        {
            var query = _context.Attendances.AsNoTracking();

            if (request.Status.HasValue)
                query = query.Where(a => a.Status == request.Status);

            if (request.FromDateOfMarking.HasValue)
                query = query.Where(a => a.DateOfMarking.ToDateOnly() >= request.FromDateOfMarking);

            if (request.ToDateOfMarking.HasValue)
                query = query.Where(a => a.DateOfMarking.ToDateOnly() <= request.ToDateOfMarking);

            if (request.CourseId.HasValue)
                query = query.Where(a => a.CourseId == request.CourseId);

            if (request.StudentId.HasValue)
                query = query.Where(a => a.StudentId == request.StudentId);

            if (request.FacultyId.HasValue)
                query = query.Where(a => a.FacultyId == request.FacultyId);

            var result = await query
                .ProjectToType<AttendanceResponseDto>()
                .ToPagedResultAsync(request.PageNumber, request.PageSize, cancellationToken);

            return result;
        }
    }
}
