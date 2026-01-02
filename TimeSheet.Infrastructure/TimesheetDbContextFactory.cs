using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace TimeSheet.Infrastructure
{
    namespace TimeSheet.Infrastructure
    {
        public class TimesheetDbContextFactory : IDesignTimeDbContextFactory<TimesheetDbContext>
        {
            public TimesheetDbContext CreateDbContext(string[] args)
            {
                // Build configuration from appsettings.json
                var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "TimeSheet.Api");
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(basePath) // looks for appsettings.json in project root
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var connectionString = configuration.GetConnectionString("TimesheetDb");

                var optionsBuilder = new DbContextOptionsBuilder<TimesheetDbContext>();
                optionsBuilder.UseSqlServer(connectionString);

                return new TimesheetDbContext(optionsBuilder.Options);
            }
        }
    }

}
