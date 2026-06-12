using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _svc;

    public EnrollmentsController(IEnrollmentService svc)
    {
        _svc = svc;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var enrollments = await _svc.GetAllAsync();
        return Ok(enrollments);
    }
}