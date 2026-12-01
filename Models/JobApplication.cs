using System.ComponentModel.DataAnnotations;
namespace SmartCampusPlacementPortal.Models;
public class JobApplication
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public StudentProfile? StudentProfile { get; set; }
    public int JobDriveId { get; set; }
    public JobDrive? JobDrive { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    [Required, MaxLength(30)] public string Status { get; set; } = "Applied";
}
