namespace TimeSheet.Infrastructure.Repositories.Reports
{
    public class EmployeeHoursAggregation
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public decimal TotalHours { get; set; }
        public decimal BillableHours { get; set; }
        public decimal NonBillableHours { get; set; }
        public int ProjectCount { get; set; }
        public int DistinctDays { get; set; }
    }
}
