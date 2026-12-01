using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCampusPlacementPortal.Data;
namespace SmartCampusPlacementPortal.Controllers;
[ApiController,Route("api/dashboard"),Authorize(Roles="PlacementOfficer")]
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _db;public DashboardController(ApplicationDbContext db)=>_db=db;
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var totalStudents=await _db.StudentProfiles.CountAsync();var totalJobs=await _db.JobDrives.CountAsync();var totalApplications=await _db.JobApplications.CountAsync();var shortlisted=await _db.JobApplications.CountAsync(a=>a.Status=="Shortlisted"||a.Status=="Selected");
        var companyWise=await _db.JobApplications.GroupBy(a=>a.JobDrive!.CompanyName).Select(g=>new { Company=g.Key,Applications=g.Count() }).OrderByDescending(x=>x.Applications).ToListAsync();
        var departmentWise=await _db.JobApplications.GroupBy(a=>a.StudentProfile!.Department).Select(g=>new { Department=g.Key,Applications=g.Count() }).OrderByDescending(x=>x.Applications).ToListAsync();
        return Ok(new { totalStudents,totalJobs,totalApplications,shortlisted,companyWise,departmentWise });
    }
}
