using System.Transactions;
using APBD_KOLOKWIUM_1.Data;
using APBD_KOLOKWIUM_1.DTOs;
using APBD_KOLOKWIUM_1.Entities;
using APBD_KOLOKWIUM_1.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace APBD_KOLOKWIUM_1.Services;

public class SchoolService : ISchoolService
{
    private readonly AppDbContext _context;

    public SchoolService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<List<ProfessorResponse>> GetAllByLastName(string? lastName)
    {
        IQueryable<Professor> query = _context.Professors
            .AsQueryable()
            .Include(p => p.Courses).ThenInclude(c => c.Enrollments).ThenInclude(enrollment => enrollment.Student)
            .Include(professor => professor.Department);

        if (!string.IsNullOrEmpty(lastName))
        {
            var pattern = $"%{lastName}%";
            query = query.Where(p => EF.Functions.Like(p.LastName, pattern));
        }

        var result = await query.ToListAsync();
        return result.Select(p =>
            new ProfessorResponse(
                p.ProfessorId,
                p.FirstName,
                p.LastName,
                p.Email,
                p.Department.Name,
                p.Courses.Select(c => new CourseResponse(
                    c.CourseId,
                    c.Title,
                    c.Credits,
                    c.Semester,
                    c.Enrollments.Select(e => new EnrollmentResponse(
                        e.Grade,
                        e.Status,
                        new StudentResponse(
                            e.Student.StudentId,
                            e.Student.FirstName,
                            e.Student.LastName,
                            e.Student.Email,
                            e.Student.EnrollmentYear
                        )
                    )).ToList()
                )).ToList()
            )
        ).ToList();
    }


    public async Task<bool> CreateNewCourse(CourseRequest request)
    {
        using (var tr = new TransactionScope())
        {
            var professor = await _context.Professors
                .AsQueryable()
                .Where(p => p.LastName == request.ProfessorsLastName)
                .FirstOrDefaultAsync();

            if (professor == null)
            {
                throw new NotFoundException("Professor does not exist");
            }

            foreach (var id in request.Students)
            {
                var student = await _context.Students
                    .AsQueryable()
                    .Where(s => s.StudentId == id)
                    .FirstOrDefaultAsync();

                if (student == null)
                {
                    throw new NotFoundException("Student does not exist");
                }
            }

            List<Enrollment> enrollments = [];

            var course = new Course
            {
                Title = request.Title,
                Credits = request.Credits,
                Semester = request.Semester,
                ProfessorId = professor.ProfessorId
            };

            enrollments.AddRange(request.Students.Select(id => new Enrollment
                { CourseId = course.CourseId, StudentId = id, Status = "Started" }));

            course.Enrollments = enrollments;

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }

        return true;
    }
}