namespace TimeSheet.ServiceLayer.models.reports
{
    public class BillableNonBillableSummaryDto
    {
        public decimal BillableHours { get; init; }
        public decimal NonBillableHours { get; init; }
        public decimal TotalHours { get; init; }
        public decimal BillablePercentage { get; init; }
        public decimal NonBillablePercentage { get; init; }
    }

}
