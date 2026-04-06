using CompanyDashboardAPI.Models;

namespace CompanyDashboardAPI.Repositories;

public interface IUserDashboardRepository
{
    Task<List<Applicant>> GetUserApplicationsAsync(string email, int daysBack);
}
