using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCampusPlacementPortal.Data;
using SmartCampusPlacementPortal.Dtos;
using SmartCampusPlacementPortal.Models;
namespace SmartCampusPlacementPortal.Controllers;
[ApiController, Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly ApplicationDbContext _db; public JobsController(ApplicationDbContext db)=>_db=db;
    [HttpGet] public async Task<IActionResult> GetJobs() => Ok(await _db.JobDrives.AsNoTracking().Where(j=>j.ApplicationDeadline>=DateTime.UtcNow).Select(j=>new { j.Id,j.CompanyName,j.JobTitle,j.PackageLpa,j.Location,j.Eligibility,j.ApplicationDeadline }).ToListAsync());
    [HttpGet("{id:int}")] public async Task<IActionResult> GetJob(int id) { var job=await _db.JobDrives.FindAsync(id); return job is null?NotFound():Ok(job); }
    [Authorize(Roles="Recruiter,PlacementOfficer"), HttpPost]
    public async Task<IActionResult> CreateJob(CreateJobDto dto)
    {
        var job=new JobDrive { CompanyName=dto.CompanyName,JobTitle=dto.JobTitle,PackageLpa=dto.PackageLpa,Location=dto.Location,Eligibility=dto.Eligibility,ApplicationDeadline=dto.ApplicationDeadline,RecruiterId=User.FindFirstValue(ClaimTypes.NameIdentifier)! };
        _db.JobDrives.Add(job); await _db.SaveChangesAsync(); return CreatedAtAction(nameof(GetJob),new { id=job.Id },job);
    }
    [Authorize(Roles="Recruiter,PlacementOfficer"), HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteJob(int id) { var job=await _db.JobDrives.FindAsync(id); if(job is null)return NotFound(); if(User.IsInRole("Recruiter") && job.RecruiterId!=User.FindFirstValue(ClaimTypes.NameIdentifier))return Forbid(); _db.JobDrives.Remove(job); await _db.SaveChangesAsync(); return NoContent(); }
}
