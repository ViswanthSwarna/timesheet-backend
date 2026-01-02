using Microsoft.EntityFrameworkCore;
using TimeSheet.Constants;
using TimeSheet.Domain;

namespace TimeSheet.Infrastructure
{
    public class TimesheetDbContext : DbContext
    {
        public TimesheetDbContext(DbContextOptions<TimesheetDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<ProjectAssignment> ProjectAssignments => Set<ProjectAssignment>();
        public DbSet<WeeklyTimeSheet> WeeklyTimeSheets => Set<WeeklyTimeSheet>();
        public DbSet<TimesheetEntry> TimesheetEntries => Set<TimesheetEntry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // USER ↔ ROLE (M:M)
            modelBuilder.Entity<UserRole>()
                .HasKey(x => new { x.UserId, x.RoleId });

            // PROJECT ASSIGNMENT
            modelBuilder.Entity<ProjectAssignment>()
                .HasIndex(x => new { x.ProjectId, x.UserId, x.StartDate })
                .IsUnique();

            modelBuilder.Entity<ProjectAssignment>()
                .HasOne(x => x.User)
                .WithMany(x => x.ProjectAssignments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectAssignment>()
                .HasOne(x => x.Project)
                .WithMany(x => x.Assignments)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // WEEKLY TIMESHEET
            modelBuilder.Entity<WeeklyTimeSheet>()
                .HasIndex(x => new { x.UserId, x.WeekStart })
                .IsUnique();

            modelBuilder.Entity<WeeklyTimeSheet>()
                .HasOne(x => x.User)
                .WithMany(x => x.TimeSheets)
                .HasForeignKey(x => x.UserId);

            // TIMESHEET ENTRY
            modelBuilder.Entity<TimesheetEntry>()
                .HasIndex(x => new { x.ProjectId, x.WorkDate, x.WeeklyTimeSheetId })
                .IsUnique(); 

            modelBuilder.Entity<TimesheetEntry>()
                .Property(x => x.Hours)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TimesheetEntry>()
                .HasOne(x => x.Project)
                .WithMany(x => x.TimeSheetEntries)
                .HasForeignKey(x => x.ProjectId);

            modelBuilder.Entity<TimesheetEntry>()
                .HasOne(x => x.WeeklyTimeSheet)
                .WithMany(x => x.Entries)
                .HasForeignKey(x => x.WeeklyTimeSheetId);

            // PROJECT

            modelBuilder.Entity<Project>()
                .HasIndex(x => x.ProjectCode)
                .IsUnique();

            // ROLE SEED
            var managerRoleId = Guid.NewGuid();
            var employeeRoleId = Guid.NewGuid();

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = managerRoleId, Name = RoleNames.Manager },
                new Role { Id = employeeRoleId, Name = RoleNames.Employee }
            );

            base.OnModelCreating(modelBuilder);
        }

    }
}
