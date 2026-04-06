using CompanyDashboardAPI.DTOs;
using CompanyDashboardAPI.Models;

namespace CompanyDashboardAPI.Services;

public class CompanyDashboardService : ICompanyDashboardService
{
    public DashboardStatsDto GetDashboardStats(DashboardPayloadDto payload)
    {
        var endDate = DateTime.UtcNow.Date;
        var startDate = endDate.AddDays(-payload.Days);

        var stats = payload.DailyStats.Where(s => s.Date >= startDate && s.Date <= endDate).ToList();
        
        var totalViews = stats.Sum(s => s.JobsViewed);
        var totalApplied = stats.Sum(s => s.JobsApplied);
        var totalJobs = payload.Jobs.Count(j => j.IsActive);

        var chartData = new List<DailyStatDto>();
        for (int i = payload.Days; i >= 0; i--)
        {
            var date = endDate.AddDays(-i);
            var statForDate = stats.FirstOrDefault(s => s.Date.Date == date.Date);
            
            chartData.Add(new DailyStatDto
            {
                Date = date.ToString("MMM dd"), 
                JobsApplied = statForDate?.JobsApplied ?? 0,
                JobsViewed = statForDate?.JobsViewed ?? 0
            });
        }

        return new DashboardStatsDto
        {
            TotalJobViews = totalViews,
            TotalJobApplied = totalApplied,
            TotalJobOpened = totalJobs,
            ChartData = chartData
        };
    }

    public ApplicantSummaryDto GetApplicantSummary(DashboardPayloadDto payload)
    {
        var grouped = payload.Applicants.GroupBy(a => a.Type).ToDictionary(g => g.Key, g => g.Count());

        return new ApplicantSummaryDto
        {
            FullTime = grouped.GetValueOrDefault(ApplicantType.FullTime, 0),
            PartTime = grouped.GetValueOrDefault(ApplicantType.PartTime, 0),
            Contract = grouped.GetValueOrDefault(ApplicantType.Contract, 0),
            Internship = grouped.GetValueOrDefault(ApplicantType.Internship, 0),
            Remote = grouped.GetValueOrDefault(ApplicantType.Remote, 0)
        };
    }

    public IEnumerable<JobUpdateDto> GetLatestJobUpdates(DashboardPayloadDto payload)
    {
        var topUpdates = payload.JobUpdates.OrderByDescending(u => u.CreatedAt).Take(20);

        return topUpdates.Select(u => new JobUpdateDto
        {
            Message = u.Message,
            TimeAgo = GetTimeAgo(u.CreatedAt)
        });
    }

    public JobListingStatsDto GetJobListingStats(DashboardPayloadDto payload)
    {
        var endDate = DateTime.UtcNow.Date;
        var startDate = endDate.AddDays(-payload.Days);

        var dailyStats = payload.DailyStats.Where(s => s.Date >= startDate && s.Date <= endDate).ToList();
        var topStats = GetDashboardStats(payload);

        var totalDirect = dailyStats.Sum(s => s.ViewsDirect);
        var totalSocial = dailyStats.Sum(s => s.ViewsSocial);
        var totalOrganic = dailyStats.Sum(s => s.ViewsOrganic);
        var totalOther = dailyStats.Sum(s => s.ViewsOther);

        double totalTraffic = totalDirect + totalSocial + totalOrganic + totalOther;
        var trafficDto = new TrafficChannelDto
        {
            Direct = totalTraffic > 0 ? Math.Round((totalDirect / totalTraffic) * 100, 1) : 0,
            Social = totalTraffic > 0 ? Math.Round((totalSocial / totalTraffic) * 100, 1) : 0,
            Organic = totalTraffic > 0 ? Math.Round((totalOrganic / totalTraffic) * 100, 1) : 0,
            Other = totalTraffic > 0 ? Math.Round((totalOther / totalTraffic) * 100, 1) : 0
        };

        var viewStats = new List<DailyViewsDto>();
        for (int i = payload.Days; i >= 0; i--)
        {
            var date = endDate.AddDays(-i);
            var statForDate = dailyStats.FirstOrDefault(s => s.Date.Date == date.Date);
            
            viewStats.Add(new DailyViewsDto
            {
                Date = date.ToString("dd MMM"), 
                Views = statForDate?.JobsViewed ?? 0
            });
        }

        return new JobListingStatsDto
        {
            TotalViews = topStats.TotalJobViews,
            TotalApplied = topStats.TotalJobApplied,
            TrafficChannels = trafficDto,
            ViewStats = viewStats
        };
    }

    private string GetTimeAgo(DateTime dateTime)
    {
        var timespan = DateTime.UtcNow - dateTime;
        if (timespan.TotalMinutes < 60) return $"{(int)timespan.TotalMinutes} mins ago";
        if (timespan.TotalHours < 24) return $"{(int)timespan.TotalHours} hours ago";
        return $"{(int)timespan.TotalDays} days ago";
    }
}
