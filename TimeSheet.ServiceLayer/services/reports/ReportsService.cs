using AutoMapper;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.models.reports;

namespace TimeSheet.ServiceLayer.services.reports
{
    public class ReportsService : IReportsService
    {
        private readonly IReportsRepository _repository;
        private readonly IMapper _mapper;

        public ReportsService(
            IReportsRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<EmployeeHoursSummaryDto>> GetEmployeeSummaryAsync(
            DateOnly fromDate,
            DateOnly toDate)
        {
            var data = await _repository.GetEmployeeSummaryAsync(fromDate, toDate);
            return _mapper.Map<List<EmployeeHoursSummaryDto>>(data);
        }

        public async Task<List<ProjectWiseHoursSummaryDto>> GetProjectSummaryAsync(
            DateOnly fromDate,
            DateOnly toDate)
        {
            var data = await _repository.GetProjectSummaryAsync(fromDate, toDate);
            return _mapper.Map<List<ProjectWiseHoursSummaryDto>>(data);
        }

        public async Task<BillableNonBillableSummaryDto> GetBillableSummaryAsync(
            DateOnly fromDate,
            DateOnly toDate)
        {
            var agg = await _repository.GetBillableSummaryAsync(fromDate, toDate);

            var billable = agg?.BillableHours ?? 0;
            var nonBillable = agg?.NonBillableHours ?? 0;
            var total = billable + nonBillable;

            return new BillableNonBillableSummaryDto
            {
                BillableHours = billable,
                NonBillableHours = nonBillable,
                TotalHours = total,
                BillablePercentage = total == 0 ? 0 : Math.Round((billable / total) * 100, 2),
                NonBillablePercentage = total == 0 ? 0 : Math.Round((nonBillable / total) * 100, 2)
            };
        }
    }
}
