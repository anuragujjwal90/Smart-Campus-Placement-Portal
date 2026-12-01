using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartCampusPlacementPortal.Models;
namespace SmartCampusPlacementPortal.Data;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<JobDrive> JobDrives => Set<JobDrive>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<StudentProfile>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<StudentProfile>().HasIndex(x => x.UserId).IsUnique();
        builder.Entity<JobDrive>().HasOne(x => x.Recruiter).WithMany().HasForeignKey(x => x.RecruiterId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<JobApplication>().HasOne(x => x.StudentProfile).WithMany().HasForeignKey(x => x.StudentProfileId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<JobApplication>().HasOne(x => x.JobDrive).WithMany(x => x.Applications).HasForeignKey(x => x.JobDriveId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<JobApplication>().HasIndex(x => new { x.StudentProfileId, x.JobDriveId }).IsUnique();
        builder.Entity<JobDrive>().Property(x => x.PackageLpa).HasPrecision(8, 2);
        builder.Entity<StudentProfile>().Property(x => x.CGPA).HasPrecision(4, 2);
    }
}
