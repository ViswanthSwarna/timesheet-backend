using TimeSheet.Domain;

namespace TimeSheet.Infrastructure.repository.interfaces
{
    public interface IWeeklyTimesheetRepository : IRepository<WeeklyTimeSheet>
    {
        Task<List<WeeklyTimeSheet>> GetSubmittedTimesheets();

        Task SubmitAsync(Guid id);

        Task<WeeklyTimeSheet?> GetByUserAndWeekAsync(Guid userId, DateOnly weekStart);
    }

}
