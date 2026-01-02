using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TimeSheet.Domain;

public class TimesheetEntry
{
    public Guid Id { get; set; }

    [Required]
    public Guid WeeklyTimeSheetId { get; set; }

    [Required]
    public Guid ProjectId { get; set; }

    [Required]
    public DateOnly WorkDate { get; set; }

    [Range(0, 24)]
    public decimal Hours { get; set; }

    [ForeignKey(nameof(WeeklyTimeSheetId))]
    public WeeklyTimeSheet WeeklyTimeSheet { get; set; } = null!;

    [ForeignKey(nameof(ProjectId))]
    public Project Project { get; set; } = null!;
}
