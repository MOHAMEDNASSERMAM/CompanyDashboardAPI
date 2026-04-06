using CompanyDashboardAPI.DTOs;
using CompanyDashboardAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyDashboardAPI.Controllers;

[ApiController]
[Route("api/user/dashboard")]
public class UserDashboardController : ControllerBase
{
    private readonly IUserDashboardService _service;

    public UserDashboardController(IUserDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<UserDashboardDto>> GetDashboardMetrics([FromQuery] string email, [FromQuery] int days = 30)
    {
        try
        {
            var metrics = await _service.GetUserDashboardMetricsAsync(email, days);
            return Ok(metrics);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
