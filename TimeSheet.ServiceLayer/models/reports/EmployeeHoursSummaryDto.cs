namespace TimeSheet.ServiceLayer.models.reports
{
    public class EmployeeHoursSummaryDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public decimal TotalHours { get; set; }
        public decimal BillableHours { get; set; }
        public decimal NonBillableHours { get; set; }
        public int ProjectCount { get; set; }
        public decimal AvgHoursPerDay { get; set; }
    }

}
