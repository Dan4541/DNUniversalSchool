using DNUniversalSchool.Models;
using Microsoft.EntityFrameworkCore;

namespace DNUniversalSchool.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Score> Scores { get; set; }
        public DbSet<Professor> Professors { get; set; }
        public DbSet<ClassSchedule> ClassSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Unique indexes to avoid duplicate entries
            //modelBuilder.Entity<User>()
            //    .HasIndex(u => u.UserName)
            //    .IsUnique();

            //modelBuilder.Entity<Student>()
            //    .HasIndex(s => s.Email)
            //    .IsUnique();

            //modelBuilder.ApplyConfiguration(new ConfigureUserEntity());
            //modelBuilder.ApplyConfiguration(new ConfigureProfessorEntity());
            //modelBuilder.ApplyConfiguration(new ConfigureStudentEntity());
            //modelBuilder.ApplyConfiguration(new ConfigureCourseEntity());

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var HashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(HashBytes);
            }
        }

    }
}
