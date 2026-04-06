namespace CompanyDashboardAPI.Models;

public class Applicant
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public ApplicantType Type { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
}

public enum ApplicantType
{
    FullTime,
    PartTime,
    Contract,
    Internship,
    Remote
}

public enum ApplicationStatus
{
    Pending,
    InReview,
    Shortlisted,
    Interviewed,
    Unsuitable,
    Declined,
    Hired
}
