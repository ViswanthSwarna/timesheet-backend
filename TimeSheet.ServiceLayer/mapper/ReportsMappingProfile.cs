using AutoMapper;
using TimeSheet.Infrastructure.Repositories.Reports;
using TimeSheet.ServiceLayer.models.reports;

namespace TimeSheet.ServiceLayer.mapper
{
    public class ReportsMappingProfile : Profile
    {
        public ReportsMappingProfile()
        {
            CreateMap<EmployeeHoursAggregation, EmployeeHoursSummaryDto>()
                .ForMember(d => d.AvgHoursPerDay,
                    opt => opt.MapFrom(s =>
                        s.DistinctDays == 0 ? 0 : s.TotalHours / s.DistinctDays));

            CreateMap<ProjectHoursAggregation, ProjectWiseHoursSummaryDto>()
                .ForMember(d => d.BillableHours,
                    opt => opt.MapFrom(s => s.Billable ? s.TotalHours : 0))
                .ForMember(d => d.NonBillableHours,
                    opt => opt.MapFrom(s => s.Billable ? 0 : s.TotalHours));
        }
    }

}
