namespace TimeSheet.Infrastructure.Repositories.Reports
{
    public class ProjectHoursAggregation
    {
        public string ProjectCode { get; set; } = null!;
        public string ProjectName { get; set; } = null!;
        public string ClientName { get; set; } = null!;
        public bool Billable { get; set; }
        public decimal TotalHours { get; set; }
        public int EmployeeCount { get; set; }
    }
}
