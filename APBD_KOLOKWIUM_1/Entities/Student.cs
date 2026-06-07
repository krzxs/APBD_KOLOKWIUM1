namespace APBD_KOLOKWIUM_1.Entities;

public class Student
{
    public int StudentId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int EnrollmentYear { get; set; }

    public List<Enrollment> Enrollments { get; set; } = [];
}