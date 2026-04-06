using CompanyDashboardAPI.Data;
using CompanyDashboardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyDashboardAPI.Repositories;

public class CompanyDashboardRepository : ICompanyDashboardRepository
{
    private readonly AppDbContext _context;

    public CompanyDashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DailyStat>> GetStatsAsync(int companyUserId, DateTime startDate, DateTime endDate)
    {
        return await _context.DailyStats
            .Where(ds => ds.CompanyUserId == companyUserId && ds.Date >= startDate && ds.Date <= endDate)
            .OrderBy(ds => ds.Date)
            .ToListAsync();
    }

    public async Task<(int TotalViews, int TotalApplied, int TotalJobs)> GetTotalTopStatsAsync(int companyUserId, DateTime? startDate = null, DateTime? endDate = null)
    {
        int totalViews, totalApplied;

        if (startDate.HasValue && endDate.HasValue)
        {
            var stats = await _context.DailyStats
                .Where(ds => ds.CompanyUserId == companyUserId && ds.Date >= startDate && ds.Date <= endDate)
                .ToListAsync();
            
            totalViews = stats.Sum(s => s.JobsViewed);
            totalApplied = stats.Sum(s => s.JobsApplied);
        }
        else
        {
            totalViews = await _context.Jobs.Where(j => j.CompanyUserId == companyUserId).SumAsync(j => j.Views);
            totalApplied = await _context.Applicants.Include(a => a.Job).Where(a => a.Job.CompanyUserId == companyUserId).CountAsync();
        }

        var totalJobs = await _context.Jobs.CountAsync(j => j.CompanyUserId == companyUserId);
        
        return (totalViews, totalApplied, totalJobs);
    }

    public async Task<Dictionary<ApplicantType, int>> GetApplicantSummaryAsync(int companyUserId)
    {
        var applicants = await _context.Applicants
            .Include(a => a.Job)
            .Where(a => a.Job.CompanyUserId == companyUserId)
            .GroupBy(a => a.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        return applicants.ToDictionary(a => a.Type, a => a.Count);
    }


    public async Task<IEnumerable<JobUpdate>> GetLatestJobUpdatesAsync(int companyUserId, int count)
    {
        return await _context.JobUpdates
            .Where(j => j.CompanyUserId == companyUserId)
            .OrderByDescending(j => j.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
    public async Task<(int Direct, int Social, int Organic, int Other)> GetTrafficStatsAsync(int companyUserId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.DailyStats.Where(ds => ds.CompanyUserId == companyUserId);

        if (startDate.HasValue && endDate.HasValue)
        {
            query = query.Where(ds => ds.Date >= startDate && ds.Date <= endDate);
        }

        var stats = await query
            .GroupBy(ds => ds.CompanyUserId)
            .Select(g => new
            {
                Direct = g.Sum(s => s.ViewsDirect),
                Social = g.Sum(s => s.ViewsSocial),
                Organic = g.Sum(s => s.ViewsOrganic),
                Other = g.Sum(s => s.ViewsOther)
            })
            .FirstOrDefaultAsync();

        if (stats == null) return (0, 0, 0, 0);
        return (stats.Direct, stats.Social, stats.Organic, stats.Other);
    }
}
