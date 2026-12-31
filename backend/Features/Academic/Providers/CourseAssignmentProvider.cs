using Backend.Features.Academic.Models.CourseAssignments;
using Backend.Features.Academic.Providers.Interfaces;
using Backend.Infrastructure.Persistence;
using Backend.Shared.Providers;
using Microsoft.EntityFrameworkCore;

namespace Backend.Features.Academic.Providers
{
    public sealed class CourseAssignmentProvider
        : GeneralProvider<CourseAssignment>,
            ICourseAssignmentProvider
    {
        public CourseAssignmentProvider(ApplicationDbContext context)
            : base(context) { }

        public async Task<bool> AlreadyAssignedToFacultyAsync(Guid courseId, Guid facultyId) =>
            await _dbSet.AnyAsync(ca => ca.CourseId == courseId && ca.FacultyId == facultyId);
    }
}
