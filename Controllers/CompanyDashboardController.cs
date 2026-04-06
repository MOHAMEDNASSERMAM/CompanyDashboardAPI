using CompanyDashboardAPI.DTOs;
using CompanyDashboardAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyDashboardAPI.Controllers;

[ApiController]
[Route("api/company/dashboard")]
public class CompanyDashboardController : ControllerBase
{
    private readonly ICompanyDashboardService _dashboardService;

    public CompanyDashboardController(ICompanyDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpPost("stats")]
    public IActionResult GetStats([FromBody] DashboardPayloadDto payload)
    {
        if (payload == null) return BadRequest("Payload cannot be null");
        var data = _dashboardService.GetDashboardStats(payload);
        return Ok(data);
    }

    [HttpPost("applicants-summary")]
    public IActionResult GetApplicantSummary([FromBody] DashboardPayloadDto payload)
    {
        if (payload == null) return BadRequest("Payload cannot be null");
        var data = _dashboardService.GetApplicantSummary(payload);
        return Ok(data);
    }

    [HttpPost("job-updates")]
    public IActionResult GetJobUpdates([FromBody] DashboardPayloadDto payload)
    {
        if (payload == null) return BadRequest("Payload cannot be null");
        var data = _dashboardService.GetLatestJobUpdates(payload);
        return Ok(data);
    }

    [HttpPost("job-listing-stats")]
    public IActionResult GetJobListingStats([FromBody] DashboardPayloadDto payload)
    {
        if (payload == null) return BadRequest("Payload cannot be null");
        var data = _dashboardService.GetJobListingStats(payload);
        return Ok(data);
    }
}
