using CompanyDashboardAPI.Models;

namespace CompanyDashboardAPI.Repositories;

public interface ICompanyDashboardRepository
{
    Task<IEnumerable<DailyStat>> GetStatsAsync(int companyUserId, DateTime startDate, DateTime endDate);
    Task<(int TotalViews, int TotalApplied, int TotalJobs)> GetTotalTopStatsAsync(int companyUserId, DateTime? startDate = null, DateTime? endDate = null);
    Task<Dictionary<ApplicantType, int>> GetApplicantSummaryAsync(int companyUserId);
    Task<IEnumerable<JobUpdate>> GetLatestJobUpdatesAsync(int companyUserId, int count);
    Task<(int Direct, int Social, int Organic, int Other)> GetTrafficStatsAsync(int companyUserId, DateTime? startDate = null, DateTime? endDate = null);
}
