using APBD_KOLOKWIUM_1.DTOs;
using APBD_KOLOKWIUM_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_KOLOKWIUM_1.Controllers;

[ApiController]
[Route("api/courses ")]
public class CoursesController : ControllerBase
{
    private readonly ISchoolService _service;

    public CoursesController(ISchoolService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> CreateNewCourse(CourseRequest courseRequest)
    {
        await _service.CreateNewCourse(courseRequest);
        return Created();
    }
}