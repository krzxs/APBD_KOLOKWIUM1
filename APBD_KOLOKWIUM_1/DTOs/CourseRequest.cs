namespace APBD_KOLOKWIUM_1.DTOs;

public record CourseRequest(
    string ProfessorsLastName,
    string Title,
    int Credits,
    int Semester,
    List<int> Students
);