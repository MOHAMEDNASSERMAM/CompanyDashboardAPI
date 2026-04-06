namespace CompanyDashboardAPI.Models;

public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public JobType Type { get; set; } 
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Views { get; set; } = 0;

    public int CompanyUserId { get; set; }
    public CompanyUser CompanyUser { get; set; } = null!;
}

public enum JobType
{
    FullTime,
    PartTime,
    Contract,
    Internship,
    Remote
}
