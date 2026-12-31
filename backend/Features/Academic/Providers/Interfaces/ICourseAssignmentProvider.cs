using Backend.Features.Academic.Models.CourseAssignments;
using Backend.Shared.Providers.Interfaces;

namespace Backend.Features.Academic.Providers.Interfaces
{
    public interface ICourseAssignmentProvider : IGeneralProvider<CourseAssignment>
    {
        Task<bool> AlreadyAssignedToFacultyAsync(Guid courseId, Guid facultyId);
    }
}
