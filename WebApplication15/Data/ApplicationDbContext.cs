using Microsoft.EntityFrameworkCore;
using WebApplication15.Model;

namespace WebApplication15.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> op) : DbContext(op)
    {
        private DbSet<Student> students { set; get; }
        private DbSet<Course> courses { set; get; }
        private DbSet<StudentCourse> studentCourses { set; get; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>()
                .HasKey(x => new { x.StudentId, x.CourseId });

            modelBuilder.Entity<StudentCourse>().HasOne(x => x.Student).WithMany(x => x.StudentCourses).HasForeignKey(x => x.StudentId);

            modelBuilder.Entity<StudentCourse>().HasOne(x => x.Course).WithMany(x => x.StudentCourses).HasForeignKey(x => x.CourseId);
        }
    }
}