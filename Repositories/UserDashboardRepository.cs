using CompanyDashboardAPI.Data;
using CompanyDashboardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyDashboardAPI.Repositories;

public class UserDashboardRepository : IUserDashboardRepository
{
    private readonly AppDbContext _context;

    public UserDashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Applicant>> GetUserApplicationsAsync(string email, int daysBack)
    {
        var minDate = DateTime.UtcNow.AddDays(-daysBack);

        return await _context.Applicants
            .Include(a => a.Job)
            .ThenInclude(j => j.CompanyUser)
            .Where(a => a.Email.ToLower() == email.ToLower() && a.AppliedAt >= minDate)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();
    }
}
