using APBD_KOLOKWIUM_1.DTOs;

namespace APBD_KOLOKWIUM_1.Services;

public interface ISchoolService
{
    Task<List<ProfessorResponse>> GetAllByLastName(string? lastName);
    Task<bool> CreateNewCourse(CourseRequest courseRequest);
}