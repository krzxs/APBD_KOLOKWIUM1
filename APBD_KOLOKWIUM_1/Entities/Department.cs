namespace APBD_KOLOKWIUM_1.Entities;

public class Department
{
    public int DepartmentId { get; set; }
    public string Name { get; set; } = null!;
    public string FacultyBuilding { get; set; } = null!;
    public decimal Budget { get; set; }

    public List<Professor> Professors { get; set; } = [];
}