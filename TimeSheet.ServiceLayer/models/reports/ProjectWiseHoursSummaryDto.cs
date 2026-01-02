namespace TimeSheet.ServiceLayer.models.reports
{
    public class ProjectWiseHoursSummaryDto
    {
        public string ProjectCode { get; set; } = null!;
        public string ProjectName { get; set; } = null!;
        public string ClientName { get; set; } = null!;

        public decimal TotalHours { get; set; }
        public decimal BillableHours { get; set; }
        public decimal NonBillableHours { get; set; }

        public decimal BillablePercentage =>
            TotalHours == 0 ? 0 : Math.Round((BillableHours / TotalHours) * 100, 2);

        public int EmployeeCount { get; set; }
    }



}
