using System.ComponentModel.DataAnnotations;

namespace TimeSheet.Domain
{
    public class Project
    {
        public Guid Id { get; set; }

        [Required, MaxLength(50)]
        public string ProjectCode { get; set; } = null!;

        [Required, MaxLength(100)]
        public string ProjectName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string ClientName { get; set; } = null!;

        public bool Billable { get; set; }

        public bool IsActive { get; set; }

        public ICollection<ProjectAssignment> Assignments { get; set; } = new List<ProjectAssignment>();
        public ICollection<TimesheetEntry> TimeSheetEntries { get; set; } = new List<TimesheetEntry>();
    }
}
