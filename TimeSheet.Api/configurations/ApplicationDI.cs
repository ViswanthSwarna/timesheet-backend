using TimeSheet.Infrastructure.repository.classes;
using TimeSheet.Infrastructure.repository.interfaces;
using TimeSheet.ServiceLayer.mapper;
using TimeSheet.ServiceLayer.services.Authentication.classes;
using TimeSheet.ServiceLayer.services.Authentication.interfaces;
using TimeSheet.ServiceLayer.services.employee;
using TimeSheet.ServiceLayer.services.projects.classes;
using TimeSheet.ServiceLayer.services.projects.interfaces;
using TimeSheet.ServiceLayer.services.reports;
using TimeSheet.ServiceLayer.services.Timesheet.classes;
using TimeSheet.ServiceLayer.services.Timesheet.interfaces;

namespace TimeSheet.Api.configurations
{
    public static class ApplicationDI
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<TimesheetService>();
            services.AddScoped<IReportsService, ReportsService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IProjectAssignmentService, ProjectAssignmentService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IReportsRepository, ReportsRepository>();
            services.AddScoped<IReportsService, ReportsService>();

            services.AddScoped<ManagerRegistrationHandler>();
            services.AddScoped<EmployeeRegistrationHandler>();
            services.AddScoped<IUserRegistrationHandlerFactory, UserRegistrationHandlerFactory>();

            services.AddScoped<SubmitTimesheetStrategy>();
            services.AddScoped<ApproveTimesheetStrategy>();
            services.AddScoped<RejectTimesheetStrategy>();

            services.AddScoped<ITimesheetService>(sp =>
            {
                var core = sp.GetRequiredService<TimesheetService>();
                var assignmentRepo = sp.GetRequiredService<IProjectAssignmentRepository>();

                return new TimesheetValidationDecorator(core, assignmentRepo);
            });

            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();

            services.AddAutoMapper(typeof(ReportsMappingProfile).Assembly);

            return services;
        }
    }


}
