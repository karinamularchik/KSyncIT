using Microsoft.EntityFrameworkCore;
using KSyncIT.Models;

namespace KSyncIT.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Resident> Residents { get; set; }
        public DbSet<Transaction> Transactions { get; set; } // Добавь, если нет
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<StudyGroup> StudyGroups { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StaffTask> StaffTasks { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<ResidentComment> ResidentComments { get; set; }
        public DbSet<TeacherRate> TeacherRates { get; set; }
        public DbSet<ProjectFile> ProjectFiles { get; set; }
        public DbSet<TrialClient> TrialClients { get; set; }
    }
}