using Backend.Features.Academic.Models.Exams.Responses;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Common.DTOs;
using Backend.Shared.Extensions;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Features.Academic.Models.Exams.Queries.GetExams
{
    public sealed class GetExamsHandler
        : IRequestHandler<GetExamsQuery, PagedResultDto<ExamResponseDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetExamsHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<ExamResponseDto>> Handle(
            GetExamsQuery request,
            CancellationToken cancellationToken
        )
        {
            var query = _context.Exams.AsNoTracking();

            if (request.Type.HasValue)
                query = query.Where(e => e.Type == request.Type);

            if (request.MinTotalMarks.HasValue)
                query = query.Where(e => e.TotalMarks >= request.MinTotalMarks);

            if (request.MaxTotalMarks.HasValue)
                query = query.Where(e => e.TotalMarks <= request.MaxTotalMarks);

            if (request.FromDateOfConduct.HasValue)
                query = query.Where(e => e.DateOfConduct.ToDateOnly() >= request.FromDateOfConduct);

            if (request.ToDateOfConduct.HasValue)
                query = query.Where(e => e.DateOfConduct.ToDateOnly() <= request.ToDateOfConduct);

            if (request.CourseId.HasValue)
                query = query.Where(e => e.CourseId == request.CourseId);

            if (request.SessionId.HasValue)
                query = query.Where(e => e.SessionId == request.SessionId);

            if (request.FacultyId.HasValue)
                query = query.Where(e => e.FacultyId == request.FacultyId);

            var result = await query
                .ProjectToType<ExamResponseDto>()
                .ToPagedResultAsync(request.PageNumber, request.PageSize, cancellationToken);

            return result;
        }
    }
}
