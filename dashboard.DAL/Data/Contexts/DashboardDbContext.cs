using dashboard.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace dashboard.DAL.Data.Contexts
{
    public class DashboardDbContext : DbContext
    {
        public DashboardDbContext(DbContextOptions<DashboardDbContext> options) : base(options)
        {

        }



        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<StudentCourse>().UseTptMappingStrategy();

            modelBuilder.Entity<StudentCourse>().ToTable("StudentCourses");
            modelBuilder.Entity<WrittenStudentCourse>().ToTable("WrittenStudentCourses");
            modelBuilder.Entity<PracticalStudentCourse>().ToTable("PracticalStudentCourses");


            modelBuilder.Entity<Student>().Property(x => x.Gpa).HasPrecision(4, 2);

            modelBuilder.Entity<WrittenStudentCourse>(e =>
            {
                e.Property(x => x.TermWork).HasPrecision(5, 2);
                e.Property(x => x.MidTerm).HasPrecision(5, 2);
                e.Property(x => x.FinalExam).HasPrecision(5, 2);
            });

            modelBuilder.Entity<PracticalStudentCourse>(e =>
            {
                e.Property(x => x.TheoryTermWork).HasPrecision(5, 2);
                e.Property(x => x.PracticalTermWork).HasPrecision(5, 2);
                e.Property(x => x.TheoryMidTerm).HasPrecision(5, 2);
                e.Property(x => x.PracticalMidTerm).HasPrecision(5, 2);
                e.Property(x => x.TheoryFinal).HasPrecision(5, 2);
                e.Property(x => x.PracticalFinal).HasPrecision(5, 2);
            });

        }


        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instractor> Instractors { get; set; }
        public DbSet<Student> Students{ get; set; }

        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<Week> Weeks { get; set; }
        public DbSet<Requestcourses> Requestcourses { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }





    }
}
