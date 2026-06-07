namespace APBD_KOLOKWIUM_1.DTOs;

public record ProfessorResponse(
    int ProfessorId,
    string FirstName,
    string LastName,
    string Email,
    string Name,
    List<CourseResponse> Courses);

public record CourseResponse(
    int CourseId,
    string Title,
    int Credits,
    int Semester,
    List<EnrollmentResponse> Enrollments
);

public record EnrollmentResponse(
    decimal? Grade,
    string Status,
    StudentResponse Student
);

public record StudentResponse(
    int StudentId,
    string FirstName,
    string LastName,
    string Email,
    int EnrollmentYear
);