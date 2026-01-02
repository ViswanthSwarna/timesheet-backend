using TimeSheet.Infrastructure.Repositories.Reports;

namespace TimeSheet.Infrastructure.repository.interfaces
{
        public interface IReportsRepository
        {
            Task<List<EmployeeHoursAggregation>> GetEmployeeSummaryAsync(
                DateOnly fromDate,
                DateOnly toDate);

            Task<List<ProjectHoursAggregation>> GetProjectSummaryAsync(
                DateOnly fromDate,
                DateOnly toDate);

            Task<BillableAggregation?> GetBillableSummaryAsync(
                DateOnly fromDate,
                DateOnly toDate);
        }
    

}
