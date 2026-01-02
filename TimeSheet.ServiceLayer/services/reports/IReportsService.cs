using TimeSheet.ServiceLayer.models.reports;

namespace TimeSheet.ServiceLayer.services.reports
{
    public interface IReportsService
    {
        Task<List<EmployeeHoursSummaryDto>> GetEmployeeSummaryAsync(DateOnly from, DateOnly to);
        Task<List<ProjectWiseHoursSummaryDto>> GetProjectSummaryAsync(DateOnly from, DateOnly to);
        Task<BillableNonBillableSummaryDto> GetBillableSummaryAsync(
    DateOnly fromDate,
    DateOnly toDate);


    }
}
