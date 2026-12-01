using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCampusPlacementPortal.Data;
using SmartCampusPlacementPortal.Models;
using SmartCampusPlacementPortal.Dtos;
namespace SmartCampusPlacementPortal.Controllers;
[ApiController, Route("api/students")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _db; public StudentsController(ApplicationDbContext db)=>_db=db;
    [HttpGet("me"),Authorize(Roles="Student")]
    public async Task<IActionResult> Me() { var uid=User.FindFirstValue(ClaimTypes.NameIdentifier); var profile=await _db.StudentProfiles.Include(s=>s.User).Where(s=>s.UserId==uid).Select(s=>new { s.Id,s.FullName,s.Department,s.CGPA,s.GraduationYear,s.ResumePath,Email=s.User!.Email }).FirstOrDefaultAsync(); return profile is null?NotFound():Ok(profile); }
    [HttpPut("me"),Authorize(Roles="Student")]
    public async Task<IActionResult> UpdateMe(UpdateStudentProfileDto input) { var uid=User.FindFirstValue(ClaimTypes.NameIdentifier); var p=await _db.StudentProfiles.FirstOrDefaultAsync(s=>s.UserId==uid); if(p is null)return NotFound(); p.FullName=input.FullName;p.Department=input.Department;p.CGPA=input.CGPA;p.GraduationYear=input.GraduationYear;await _db.SaveChangesAsync();return Ok(p); }
    [HttpPost("me/resume"),Authorize(Roles="Student")]
    public async Task<IActionResult> UploadResume(IFormFile file)
    {
        if(file is null || file.Length==0)return BadRequest(new { message="Please select a file." });
        if(file.Length>5*1024*1024)return BadRequest(new { message="Resume must be 5 MB or smaller." });
        var ext=Path.GetExtension(file.FileName).ToLowerInvariant(); if(ext is not ".pdf" and not ".doc" and not ".docx")return BadRequest(new { message="Only PDF, DOC or DOCX files are allowed." });
        var uid=User.FindFirstValue(ClaimTypes.NameIdentifier);var profile=await _db.StudentProfiles.FirstOrDefaultAsync(s=>s.UserId==uid);if(profile is null)return NotFound();
        var folder=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","resumes");Directory.CreateDirectory(folder);var safeName=$"{Guid.NewGuid()}{ext}";var path=Path.Combine(folder,safeName);
        await using(var stream=System.IO.File.Create(path))await file.CopyToAsync(stream);profile.ResumePath=$"/resumes/{safeName}";await _db.SaveChangesAsync();return Ok(new { resumePath=profile.ResumePath });
    }
    [HttpGet,Authorize(Roles="PlacementOfficer")]
    public async Task<IActionResult> GetAll() => Ok(await _db.StudentProfiles.AsNoTracking().Select(s=>new { s.Id,s.FullName,s.Department,s.CGPA,s.GraduationYear }).ToListAsync());
}
