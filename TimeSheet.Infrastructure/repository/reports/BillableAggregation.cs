namespace TimeSheet.Infrastructure.Repositories.Reports
{
    public class BillableAggregation
    {
        public decimal BillableHours { get; set; }
        public decimal NonBillableHours { get; set; }
    }
}
