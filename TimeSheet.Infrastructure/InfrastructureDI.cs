using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TimeSheet.Infrastructure.repository.classes;
using TimeSheet.Infrastructure.repository.interfaces;

namespace TimeSheet.Infrastructure
{
    public static class InfrastructureDI
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<TimesheetDbContext>(options =>
                options.UseSqlServer(
                    config.GetConnectionString("TimesheetDb")
                ));

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IProjectAssignmentRepository, ProjectAssignmentRepository>();
            services.AddScoped<IWeeklyTimesheetRepository, WeeklyTimesheetRepository>();
            services.AddScoped<ITimesheetEntryRepository, TimesheetEntryRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();

            return services;
        }
    }

}
