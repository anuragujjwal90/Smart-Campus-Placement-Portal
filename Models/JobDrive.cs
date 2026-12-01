using System.ComponentModel.DataAnnotations;
namespace SmartCampusPlacementPortal.Models;
public class JobDrive
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string CompanyName { get; set; } = string.Empty;
    [Required, MaxLength(120)] public string JobTitle { get; set; } = string.Empty;
    [Range(0, 1000)] public decimal PackageLpa { get; set; }
    [Required, MaxLength(100)] public string Location { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string Eligibility { get; set; } = string.Empty;
    public DateTime ApplicationDeadline { get; set; }
    [Required] public string RecruiterId { get; set; } = string.Empty;
    public ApplicationUser? Recruiter { get; set; }
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
