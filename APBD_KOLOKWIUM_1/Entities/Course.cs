namespace APBD_KOLOKWIUM_1.Entities;

public class Course
{
    public int CourseId { get; set; }
    public string Title { get; set; } = null!;
    public int Credits { get; set; }
    public int Semester { get; set; }

    public int ProfessorId { get; set; }
    public Professor Professor { get; set; } = null!;

    public List<Enrollment> Enrollments { get; set; } = [];
}