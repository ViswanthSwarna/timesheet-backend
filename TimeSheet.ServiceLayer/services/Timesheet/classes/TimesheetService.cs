using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TimeSheet.Constants;
using TimeSheet.Domain;
using TimeSheet.Infrastructure;
using TimeSheet.Infrastructure.repository.classes;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.interfaces;

namespace TimeSheet.ServiceLayer.services.Timesheet.classes
{
    public class TimesheetService : ITimesheetService
    {
        private readonly IWeeklyTimesheetRepository _weeklyTimesheetRepository;
        private readonly ITimesheetEntryRepository _timesheetEntryRepository;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _provider;

        public TimesheetService(IServiceProvider provider,
        IWeeklyTimesheetRepository weeklyTimesheetRepository, ITimesheetEntryRepository timesheetEntryRepository, IMapper mapper)
        {
            _provider = provider;
            _weeklyTimesheetRepository = weeklyTimesheetRepository;
            _timesheetEntryRepository = timesheetEntryRepository;
            _mapper = mapper;
        }

        public async Task SubmitTimesheetAsync(Guid id)
        {
            await ProcessAsync(id, _provider.GetRequiredService<SubmitTimesheetStrategy>());
        }

        public async Task ApproveAsync(Guid timesheetId, TimesheetApprovalRequestDto dto)
        {
            await ProcessAsync(timesheetId, _provider.GetRequiredService<ApproveTimesheetStrategy>(), dto);
        }

        public async Task RejectAsync(Guid timesheetId, TimesheetApprovalRequestDto dto)
        {
            await ProcessAsync(timesheetId, _provider.GetRequiredService<RejectTimesheetStrategy>(), dto);
        }

        public async Task SaveDraftAsync(Guid userId, TimesheetCreateRequestDto dto)
        {
            var existing = await _weeklyTimesheetRepository.GetByUserAndWeekAsync(userId, dto.WeekStart);

            if (existing != null && existing.Status == TimesheetStatus.Submitted)
                throw new TimesheetAlreadySubmittedException();

            var timesheet = existing ?? new WeeklyTimeSheet
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                WeekStart = dto.WeekStart,
                Status = TimesheetStatus.Draft
            };

            // Clear & rebuild entries
            timesheet.Entries.Clear();

            foreach (var e in dto.Entries)
            {
                if (e.Hours > 24)
                    throw new HoursWorkedGreaterThan24Exception();
                var timesheetEntry = _mapper.Map<TimesheetEntry>(e);
                timesheet.Entries.Add(timesheetEntry);
            }

            if (existing == null)
                await _weeklyTimesheetRepository.AddAsync(timesheet);

            await _weeklyTimesheetRepository.SaveChangesAsync();
        }

        public async Task<WeeklyTimesheetResponseDto?> GetByWeekAsync(
        Guid userId,
        DateOnly weekStart)
        {
            var ts = await _weeklyTimesheetRepository.GetByUserAndWeekAsync(userId, weekStart);

            if (ts == null)
                return null;
            return _mapper.Map<WeeklyTimesheetResponseDto>(ts);
        }

        public async Task<List<TimesheetSubmittedDto>> GetSubmittedTimesheets()
        {
            var timesheet = await _weeklyTimesheetRepository.GetSubmittedTimesheets();
            return _mapper.Map<List<TimesheetSubmittedDto>>(timesheet);
        }

        private async Task ProcessAsync(
    Guid timesheetId,
    ITimesheetActionStrategy strategy,
    TimesheetApprovalRequestDto? dto = null)
        {
            var timesheet = await _weeklyTimesheetRepository.GetByIdAsync(timesheetId)
                ?? throw new TimesheetNotFoundException();

            await strategy.ExecuteAsync(timesheet, dto);

            _weeklyTimesheetRepository.Update(timesheet);
            await _weeklyTimesheetRepository.SaveChangesAsync();
        }


    }



}
