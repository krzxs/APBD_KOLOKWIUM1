using APBD_KOLOKWIUM_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_KOLOKWIUM_1.Controllers;

[ApiController]
[Route("api/professors")]
public class ProfessorsController : ControllerBase
{
    private readonly ISchoolService _service;

    public ProfessorsController(ISchoolService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetByLastName([FromQuery] string? lastName)
    {
        var result = await _service.GetAllByLastName(lastName);
        return Ok(result);
    }
}