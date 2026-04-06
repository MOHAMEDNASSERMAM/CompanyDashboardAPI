using CompanyDashboardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyDashboardAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<CompanyUser> CompanyUsers { get; set; } = null!;
    public DbSet<Job> Jobs { get; set; } = null!;
    public DbSet<Applicant> Applicants { get; set; } = null!;
    public DbSet<DailyStat> DailyStats { get; set; } = null!;
    public DbSet<JobUpdate> JobUpdates { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configuration
        modelBuilder.Entity<CompanyUser>()
            .HasIndex(u => u.Email)
            .IsUnique();
            
        modelBuilder.Entity<Job>()
            .HasOne(j => j.CompanyUser)
            .WithMany()
            .HasForeignKey(j => j.CompanyUserId);
            
        modelBuilder.Entity<Applicant>()
            .HasOne(a => a.Job)
            .WithMany()
            .HasForeignKey(a => a.JobId);
            
        modelBuilder.Entity<DailyStat>()
            .HasOne(d => d.CompanyUser)
            .WithMany()
            .HasForeignKey(d => d.CompanyUserId);
    }
}
