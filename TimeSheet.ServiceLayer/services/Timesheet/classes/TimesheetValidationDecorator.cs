using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.exceptions;
using TimeSheet.ServiceLayer.models.timesheets;
using TimeSheet.ServiceLayer.services.Timesheet.interfaces;

namespace TimeSheet.ServiceLayer.services.Timesheet.classes
{
    public class TimesheetValidationDecorator : ITimesheetService
    {
        private readonly ITimesheetService _inner;
        private readonly IProjectAssignmentRepository _assignmentRepo;

        public TimesheetValidationDecorator(
            ITimesheetService inner,
            IProjectAssignmentRepository assignmentRepo)
        {
            _inner = inner;
            _assignmentRepo = assignmentRepo;
        }

        public async Task SaveDraftAsync(Guid userId, TimesheetCreateRequestDto dto)
        {
            var hours = dto.Entries.Select(e => e.Hours).ToList();

            if (hours.Any(x => x < 0))
                throw new HoursWorkedLessThanZeroException();

            var hoursByDate = dto.Entries
                .GroupBy(e => e.WorkDate)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Hours));

            if (hoursByDate.Any(x => x.Value > 24))
                throw new HoursWorkedGreaterThan24Exception();

            var duplicate = dto.Entries
                .GroupBy(e => new { e.ProjectId, e.WorkDate })
                .Any(g => g.Count() > 1);

            if (duplicate)
                throw new DuplicateProjectEntryException();

            foreach (var entry in dto.Entries)
            {
                var assignment = await _assignmentRepo
                    .GetActiveAssignmentAsync(userId, entry.ProjectId);

                if (assignment == null)
                    throw new ProjectNotFoundOrInActiveException();

                if (entry.WorkDate < assignment.StartDate ||
                    entry.WorkDate > assignment.EndDate)
                    throw new WorkDateOutsideAssignmentException(entry.WorkDate.ToShortDateString());
            }

            await _inner.SaveDraftAsync(userId, dto);
        }

        public Task SubmitTimesheetAsync(Guid id)
            => _inner.SubmitTimesheetAsync(id);

        public Task ApproveAsync(Guid id, TimesheetApprovalRequestDto dto)
            => _inner.ApproveAsync(id, dto);

        public Task RejectAsync(Guid id, TimesheetApprovalRequestDto dto)
            => _inner.RejectAsync(id, dto);

        public Task<WeeklyTimesheetResponseDto?> GetByWeekAsync(Guid userId, DateOnly week)
            => _inner.GetByWeekAsync(userId, week);

        public Task<List<TimesheetSubmittedDto>> GetSubmittedTimesheets() => _inner.GetSubmittedTimesheets();
    }



}
