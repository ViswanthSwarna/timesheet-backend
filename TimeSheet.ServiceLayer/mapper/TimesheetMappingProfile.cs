using AutoMapper;
using TimeSheet.ServiceLayer.models.timesheets;

namespace TimeSheet.ServiceLayer.mapper
{
    public class TimesheetMappingProfile : Profile
    {
        public TimesheetMappingProfile()
        {
            CreateMap<TimesheetEntry, TimesheetEntryDto>();
            CreateMap<TimesheetEntryDto, TimesheetEntry>();

            CreateMap<WeeklyTimeSheet, WeeklyTimesheetResponseDto>();

            CreateMap<TimesheetCreateRequestDto, WeeklyTimeSheet>();

            CreateMap<WeeklyTimeSheet, TimesheetSubmittedDto>()
                .ForMember(d => d.EmployeeName,
                    o => o.MapFrom(s => s.User.Name));
        }
    }

}
