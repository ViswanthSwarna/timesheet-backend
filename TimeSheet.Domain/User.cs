using System.ComponentModel.DataAnnotations;
using TimeSheet.Domain;

public class User
{
    public Guid Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
    public ICollection<WeeklyTimeSheet> TimeSheets { get; set; } = new List<WeeklyTimeSheet>();
}
