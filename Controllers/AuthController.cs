using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartCampusPlacementPortal.Data;
using SmartCampusPlacementPortal.Dtos;
using SmartCampusPlacementPortal.Models;
using Microsoft.EntityFrameworkCore;
namespace SmartCampusPlacementPortal.Controllers;
[ApiController, Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _users; private readonly ApplicationDbContext _db; private readonly IConfiguration _config;
    public AuthController(UserManager<ApplicationUser> users, ApplicationDbContext db, IConfiguration config) { _users=users; _db=db; _config=config; }
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (await _users.FindByEmailAsync(dto.Email) is not null) return Conflict(new { message="Email already registered." });
        var user = new ApplicationUser { UserName=dto.Email, Email=dto.Email };
        var result = await _users.CreateAsync(user, dto.Password);
        if (!result.Succeeded) return BadRequest(result.Errors.Select(e => e.Description));
        await _users.AddToRoleAsync(user, "Student");
        _db.StudentProfiles.Add(new StudentProfile { UserId=user.Id, FullName=dto.FullName, Department=dto.Department, CGPA=dto.CGPA, GraduationYear=dto.GraduationYear });
        await _db.SaveChangesAsync();
        return Created($"/api/students/me", new { message="Student registered successfully." });
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user=await _users.FindByEmailAsync(dto.Email);
        if(user is null || !await _users.CheckPasswordAsync(user,dto.Password)) return Unauthorized(new { message="Invalid email or password." });
        var roles=await _users.GetRolesAsync(user);
        var claims=new List<Claim> { new(ClaimTypes.NameIdentifier,user.Id), new(ClaimTypes.Email,user.Email ?? ""), new(JwtRegisteredClaimNames.Sub,user.Id) };
        claims.AddRange(roles.Select(r=>new Claim(ClaimTypes.Role,r)));
        var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var token=new JwtSecurityToken(_config["Jwt:Issuer"],_config["Jwt:Audience"],claims,expires:DateTime.UtcNow.AddHours(8),signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256));
        return Ok(new { token=new JwtSecurityTokenHandler().WriteToken(token), expiresAt=token.ValidTo, roles });
    }
}
