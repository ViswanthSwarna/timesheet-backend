using System.ComponentModel.DataAnnotations;
using TimeSheet.Constants;
using TimeSheet.Domain;

public class WeeklyTimeSheet
{
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    public DateOnly WeekStart { get; set; }

    [Required]
    public TimesheetStatus Status { get; set; }

    [MaxLength(500)]
    public string? ManagerComment { get; set; }

    public User User { get; set; } = null!;
    public ICollection<TimesheetEntry> Entries { get; set; } = new List<TimesheetEntry>();
}
