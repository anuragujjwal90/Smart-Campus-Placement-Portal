using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCampusPlacementPortal.Data;
using SmartCampusPlacementPortal.Dtos;
using SmartCampusPlacementPortal.Models;
namespace SmartCampusPlacementPortal.Controllers;
[ApiController, Route("api/applications")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly ApplicationDbContext _db;public ApplicationsController(ApplicationDbContext db)=>_db=db;
    [HttpPost,Authorize(Roles="Student")]
    public async Task<IActionResult> Apply(int jobDriveId)
    {
        var uid=User.FindFirstValue(ClaimTypes.NameIdentifier);var student=await _db.StudentProfiles.FirstOrDefaultAsync(s=>s.UserId==uid);if(student is null)return BadRequest(new { message="Complete your student profile first." });
        var job=await _db.JobDrives.FindAsync(jobDriveId);if(job is null)return NotFound(new { message="Job drive not found." });if(job.ApplicationDeadline<DateTime.UtcNow)return BadRequest(new { message="Application deadline has passed." });
        if(await _db.JobApplications.AnyAsync(a=>a.StudentProfileId==student.Id&&a.JobDriveId==jobDriveId))return Conflict(new { message="You have already applied for this job." });
        var app=new JobApplication { StudentProfileId=student.Id,JobDriveId=jobDriveId };_db.JobApplications.Add(app);await _db.SaveChangesAsync();return Ok(new { message="Application submitted.",applicationId=app.Id });
    }
    [HttpGet("my"),Authorize(Roles="Student")]
    public async Task<IActionResult> MyApplications() { var uid=User.FindFirstValue(ClaimTypes.NameIdentifier);return Ok(await _db.JobApplications.Where(a=>a.StudentProfile!.UserId==uid).Select(a=>new { a.Id,a.JobDrive!.CompanyName,a.JobDrive.JobTitle,a.AppliedAt,a.Status }).ToListAsync()); }
    [HttpGet("job/{jobId:int}"),Authorize(Roles="Recruiter,PlacementOfficer")]
    public async Task<IActionResult> ByJob(int jobId) { var job=await _db.JobDrives.FindAsync(jobId);if(job is null)return NotFound();if(User.IsInRole("Recruiter")&&job.RecruiterId!=User.FindFirstValue(ClaimTypes.NameIdentifier))return Forbid();return Ok(await _db.JobApplications.Where(a=>a.JobDriveId==jobId).Select(a=>new { a.Id,a.StudentProfile!.FullName,a.StudentProfile.Department,a.StudentProfile.CGPA,a.StudentProfile.ResumePath,a.Status,a.AppliedAt }).ToListAsync()); }
    [HttpPut("{id:int}/status"),Authorize(Roles="Recruiter,PlacementOfficer")]
    public async Task<IActionResult> UpdateStatus(int id,UpdateApplicationStatusDto dto)
    {
        var allowed=new[] { "Applied","Shortlisted","Rejected","Selected" };if(!allowed.Contains(dto.Status))return BadRequest(new { message="Status must be Applied, Shortlisted, Rejected or Selected." });
        var app=await _db.JobApplications.Include(a=>a.JobDrive).FirstOrDefaultAsync(a=>a.Id==id);if(app is null)return NotFound();if(User.IsInRole("Recruiter")&&app.JobDrive!.RecruiterId!=User.FindFirstValue(ClaimTypes.NameIdentifier))return Forbid();app.Status=dto.Status;await _db.SaveChangesAsync();return Ok(new { message="Application status updated.",app.Id,app.Status });
    }
}
