using CompanyDashboardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyDashboardAPI.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        // 1. Create CompanyUser if it doesn't exist
        var companyUser = context.CompanyUsers.FirstOrDefault();
        if (companyUser == null)
        {
            companyUser = new CompanyUser
            {
                CompanyName = "TechInnovate Inc.",
                Email = "hr@techinnovate.com",
                PasswordHash = "hashed_password_dummy",
                ProfilePictureUrl = "https://via.placeholder.com/150",
                CreatedAt = DateTime.UtcNow
            };
            context.CompanyUsers.Add(companyUser);
            context.SaveChanges();
        }

        // 2. Create Jobs if none exist
        var rnd = new Random();
        if (!context.Jobs.Any())
        {
            var jobs = new List<Job>
            {
                new Job { Title = "Senior Frontend Developer", Description = "React/Vue experience", Location = "New York, NY", Type = JobType.FullTime, IsActive = true, CompanyUserId = companyUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-10), Views = 120 },
                new Job { Title = "Backend Software Engineer", Description = ".NET Core & PostgreSQL", Location = "Remote", Type = JobType.Remote, IsActive = true, CompanyUserId = companyUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-8), Views = 340 },
                new Job { Title = "UX/UI Designer", Description = "Figma & Framer", Location = "London, UK", Type = JobType.Contract, IsActive = true, CompanyUserId = companyUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-5), Views = 85 },
                new Job { Title = "Marketing Intern", Description = "Social media management", Location = "Berlin, DE", Type = JobType.Internship, IsActive = false, CompanyUserId = companyUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-15), Views = 42 },
                new Job { Title = "Data Analyst", Description = "SQL & Python", Location = "San Francisco, CA", Type = JobType.PartTime, IsActive = true, CompanyUserId = companyUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-2), Views = 11 }
            };
            context.Jobs.AddRange(jobs);
            context.SaveChanges();
        }

        // Fetch jobs to link applicants
        var existingJobs = context.Jobs.ToList();

        // 3. Create Applicants
        // Force wipe to ensure fresh status data is applied
        context.Database.ExecuteSqlRaw("TRUNCATE TABLE \"Applicants\" RESTART IDENTITY");

        var numApplicants = 35;
        for (int i = 1; i <= numApplicants; i++)
        {
            var job = existingJobs[rnd.Next(existingJobs.Count)];
            var type = (ApplicantType)rnd.Next(0, 5);
            var email = i <= 20 ? "applicant1@example.com" : $"applicant{i}@example.com";
            
            // For applicant1, let's ensure some are Hired, some Shortlisted, some Unsuitable
            ApplicationStatus status;
            if (email == "applicant1@example.com")
            {
                if (i <= 5) status = ApplicationStatus.Hired;
                else if (i <= 10) status = ApplicationStatus.Interviewed;
                else if (i <= 15) status = ApplicationStatus.Unsuitable;
                else status = (ApplicationStatus)rnd.Next(0, 4); // Random other statuses
            }
            else
            {
                status = (ApplicationStatus)rnd.Next(0, 7);
            }

            context.Applicants.Add(new Applicant
            {
                FullName = $"Applicant Name {i}",
                Email = email,
                Type = type,
                Status = status,
                AppliedAt = DateTime.UtcNow.AddDays(-rnd.Next(0, 30)),
                JobId = job.Id
            });
        }
        context.SaveChanges();

        // 4. Create Job Updates
        // Force wipe to ensure fresh data is applied
        context.Database.ExecuteSqlRaw("TRUNCATE TABLE \"JobUpdates\" RESTART IDENTITY");

        var updates = new List<JobUpdate>
        {
            new JobUpdate { Message = "New candidate applied for Senior Frontend Developer", CreatedAt = DateTime.UtcNow.AddHours(-1), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Backend Software Engineer job posting is expiring soon", CreatedAt = DateTime.UtcNow.AddHours(-2), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "UX/UI Designer interview scheduled with Sarah", CreatedAt = DateTime.UtcNow.AddHours(-5), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Sarah Connor was hired for Senior Backend Engineer", CreatedAt = DateTime.UtcNow.AddHours(-8), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "New application from John Doe for Data Analyst", CreatedAt = DateTime.UtcNow.AddHours(-12), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Marketing Intern role has 15 new viewers today", CreatedAt = DateTime.UtcNow.AddHours(-18), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Product Manager position is now open for applications", CreatedAt = DateTime.UtcNow.AddDays(-1), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Interview for DevOps Engineer starting in 30 minutes", CreatedAt = DateTime.UtcNow.AddDays(-1).AddHours(-4), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Cloud Architect job description was updated", CreatedAt = DateTime.UtcNow.AddDays(-1).AddHours(-7), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Candidate feedback required for Mobile Dev role", CreatedAt = DateTime.UtcNow.AddDays(-2), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Senior HR Specialist posting closed by Admin", CreatedAt = DateTime.UtcNow.AddDays(-2).AddHours(-3), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "New message received from a potential lead dev", CreatedAt = DateTime.UtcNow.AddDays(-2).AddHours(-6), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Weekly analytics report for 'Project X' is ready", CreatedAt = DateTime.UtcNow.AddDays(-3), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Candidate John Watson shortlisted for Backend role", CreatedAt = DateTime.UtcNow.AddDays(-3).AddHours(-2), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "UX/UI Designer position recieved 50+ applications!", CreatedAt = DateTime.UtcNow.AddDays(-3).AddHours(-8), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "System maintenance scheduled for next Saturday", CreatedAt = DateTime.UtcNow.AddDays(-4), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Security alert: Multiple login attempts detected", CreatedAt = DateTime.UtcNow.AddDays(-4).AddHours(-5), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Project Manager interview with Peter Parker", CreatedAt = DateTime.UtcNow.AddDays(-5), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "New policy update for Remote working options", CreatedAt = DateTime.UtcNow.AddDays(-5).AddHours(-10), CompanyUserId = companyUser.Id },
            new JobUpdate { Message = "Sales Executive role reached 1000 views!", CreatedAt = DateTime.UtcNow.AddDays(-6), CompanyUserId = companyUser.Id }
        };
        context.JobUpdates.AddRange(updates);
        context.SaveChanges();

        // 5. Create DailyStats (for the chart) if traffic channels are not seeded
        if (!context.DailyStats.Any(ds => ds.ViewsOther > 0))
        {
            // Clear old DailyStats to avoid duplicates if re-seeding
            context.DailyStats.RemoveRange(context.DailyStats);
            context.SaveChanges();

            for (int i = 0; i <= 30; i++) // Seed for 30 days
            {
                var date = DateTime.UtcNow.AddDays(-i).Date;
                var jv = rnd.Next(15, 50);
                
                // Split views into channels
                var direct = (int)(jv * 0.35); // 35%
                var social = (int)(jv * 0.25); // 25%
                var organic = (int)(jv * 0.25); // 25%
                var other = jv - direct - social - organic; // Remaining 15%

                context.DailyStats.Add(new DailyStat
                {
                    Date = date,
                    JobsApplied = rnd.Next(2, 12),
                    JobsViewed = jv,
                    ViewsDirect = direct,
                    ViewsSocial = social,
                    ViewsOrganic = organic,
                    ViewsOther = other,
                    CompanyUserId = companyUser.Id
                });
            }
            context.SaveChanges();
        }
    }
}

