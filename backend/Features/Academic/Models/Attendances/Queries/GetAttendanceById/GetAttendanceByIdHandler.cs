using Backend.Features.Academic.Models.Attendances.Responses;
using Backend.Features.Academic.Providers.Interfaces;
using Mapster;
using MediatR;

namespace Backend.Features.Academic.Models.Attendances.Queries.GetAttendanceById
{
    public sealed class GetAttendanceByIdHandler
        : IRequestHandler<GetAttendanceByIdQuery, AttendanceResponseDto>
    {
        private readonly IAttendanceProvider _provider;

        public GetAttendanceByIdHandler(IAttendanceProvider provider)
        {
            _provider = provider;
        }

        public async Task<AttendanceResponseDto> Handle(
            GetAttendanceByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var attendance = await _provider.GetByIdAsync(request.Id, cancellationToken);

            return attendance.Adapt<AttendanceResponseDto>();
        }
    }
}
