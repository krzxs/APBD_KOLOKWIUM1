using APBD_KOLOKWIUM_1.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD_KOLOKWIUM_1.Data;

public class AppDbContext : DbContext
{
    public DbSet<Course> Courses { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
    public DbSet<Professor> Professors { get; set; }
    public DbSet<Student> Students { get; set; }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(c =>
        {
            c.HasKey(e => e.CourseId);
            c.Property(e => e.CourseId)
                .ValueGeneratedOnAdd();

            c.Property(e => e.Title)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            c.Property(e => e.Credits)
                .HasColumnType("int")
                .IsRequired();

            c.Property(e => e.Semester)
                .HasColumnType("int")
                .IsRequired();

            c.Property(e => e.ProfessorId)
                .HasColumnType("int")
                .IsRequired();

            c.HasOne(e => e.Professor)
                .WithMany(p => p.Courses)
                .HasForeignKey(e => e.ProfessorId);

            c.ToTable("Course");
        });

        modelBuilder.Entity<Department>(d =>
        {
            d.HasKey(e => e.DepartmentId);
            d.Property(e => e.DepartmentId)
                .ValueGeneratedOnAdd();

            d.Property(e => e.Name)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            d.Property(e => e.FacultyBuilding)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            d.Property(e => e.Budget)
                .HasColumnType("decimal(10, 2)")
                .IsRequired();

            d.ToTable("Departments");
        });

        modelBuilder.Entity<Enrollment>(en =>
        {
            en.HasKey(e => new { e.CourseId, e.StudentId });

            en.Property(e => e.CourseId)
                .HasColumnType("int")
                .IsRequired();

            en.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            en.Property(e => e.StudentId)
                .HasColumnType("int")
                .IsRequired();

            en.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId);

            en.Property(e => e.Grade)
                .HasColumnType("decimal(2, 1)");

            en.Property(e => e.Status)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            en.ToTable("Enrollments");
        });

        modelBuilder.Entity<Professor>(p =>
        {
            p.HasKey(e => e.ProfessorId);
            p.Property(e => e.ProfessorId)
                .ValueGeneratedOnAdd();

            p.Property(e => e.FirstName)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            p.Property(e => e.LastName)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            p.Property(e => e.Email)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            p.Property(e => e.DepartmentId)
                .HasColumnType("int")
                .IsRequired();

            p.HasOne(e => e.Department)
                .WithMany(d => d.Professors)
                .HasForeignKey(e => e.DepartmentId);

            p.ToTable("Professors");
        });


        modelBuilder.Entity<Student>(s =>
        {
            s.HasKey(e => e.StudentId);
            s.Property(e => e.StudentId)
                .ValueGeneratedOnAdd();

            s.Property(e => e.FirstName)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            s.Property(e => e.LastName)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            s.Property(e => e.Email)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            s.Property(e => e.EnrollmentYear)
                .HasColumnType("int")
                .IsRequired();
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().HasData(
            new Department { DepartmentId = 1, Name = "Computer Science", FacultyBuilding = "Building B", Budget = 10.5M }
        );

        modelBuilder.Entity<Professor>().HasData(
            new Professor { ProfessorId = 1, FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@university.edu", DepartmentId = 1 }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course { CourseId = 1, Title = "Database Systems", Credits = 5, Semester = 1, ProfessorId = 1 },
            new Course { CourseId = 5, Title = "Data Structures", Credits = 5, Semester = 1, ProfessorId = 1 }
        );

        modelBuilder.Entity<Student>().HasData(
            new Student { StudentId = 1, FirstName = "John", LastName = "Wick", Email = "john.wick@student.edu", EnrollmentYear = 2022 },
            new Student { StudentId = 2, FirstName = "Anna", LastName = "Kowalska", Email = "anna.kowalska@student.edu", EnrollmentYear = 2023 },
            new Student { StudentId = 3, FirstName = "Peter", LastName = "Nowak", Email = "peter.nowak@student.edu", EnrollmentYear = 2021 }
        );

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { CourseId = 1, StudentId = 1, Grade = 4.5M, Status = "Completed" },
            new Enrollment { CourseId = 1, StudentId = 2, Grade = 3.5M, Status = "Completed" },
            new Enrollment { CourseId = 5, StudentId = 1, Grade = 4.8M, Status = "Completed" },
            new Enrollment { CourseId = 5, StudentId = 3, Grade = 4.2M, Status = "Completed" }
        );
    }
}