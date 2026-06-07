namespace APBD_KOLOKWIUM_1.Entities;

public class Enrollment
{
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public decimal Grade { get; set; }
    public string Status { get; set; } = null!;
}