using CompanyDashboardAPI.DTOs;
using CompanyDashboardAPI.Models;
using CompanyDashboardAPI.Repositories;

namespace CompanyDashboardAPI.Services;

public class UserDashboardService : IUserDashboardService
{
    private readonly IUserDashboardRepository _repository;

    public UserDashboardService(IUserDashboardRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserDashboardDto> GetUserDashboardMetricsAsync(string email, int daysBack)
    {
        var applications = await _repository.GetUserApplicationsAsync(email, daysBack);

        var totalApplied = applications.Count;
        var interviewedCount = applications.Count(a => a.Status == ApplicationStatus.Hired);
        var unsuitableCount = applications.Count(a => a.Status == ApplicationStatus.Unsuitable);

        var otherCount = totalApplied - interviewedCount - unsuitableCount;

        var dto = new UserDashboardDto
        {
            TotalJobsApplied = totalApplied,
            Interviewed = interviewedCount,
            JobsAppliedStatus = new JobsAppliedStatusDto
            {
                UnsuitablePercentage = totalApplied > 0 ? (double)unsuitableCount / totalApplied * 100 : 0,
                InterviewedPercentage = totalApplied > 0 ? (double)interviewedCount / totalApplied * 100 : 0,
                OtherPercentage = totalApplied > 0 ? (double)otherCount / totalApplied * 100 : 0
            },
            RecentApplicationsHistory = applications.Select(a => new RecentApplicationDto
            {
                ApplicationId = a.Id,
                JobTitle = a.Job.Title,
                CompanyName = a.Job.CompanyUser?.CompanyName ?? "Unknown Company",
                Status = FormatStatus(a.Status),
                AppliedAt = a.AppliedAt
            }).ToList()
        };

        return dto;
    }

    private string FormatStatus(ApplicationStatus status)
    {
        return status switch
        {
            ApplicationStatus.InReview => "In Review",
            ApplicationStatus.Shortlisted => "Shortlisted",
            ApplicationStatus.Interviewed => "Interviewed",
            ApplicationStatus.Unsuitable => "Unsuitable",
            ApplicationStatus.Declined => "Declined",
            ApplicationStatus.Hired => "Hired",
            _ => "Pending"
        };
    }
}
