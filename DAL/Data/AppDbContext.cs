using Microsoft.EntityFrameworkCore;
using UMS.DAL.Models;

namespace UMS.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Registration>()
                .HasIndex(r => new
                {
                    r.StudentId,
                    r.CourseId,
                    r.SemesterId
                })
                .IsUnique();
        }
    }
}