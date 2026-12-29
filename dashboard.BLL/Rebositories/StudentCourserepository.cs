using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Rebositories
{
    public class StudentCourserepository : IStudentCourseRepository
    {
        private readonly DashboardDbContext _context;

        public StudentCourserepository(DashboardDbContext context)
        {
            _context = context;
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public IEnumerable<StudentCourse> GetAllByCourseId(int CourseId)
        {
            return _context.StudentCourses.Include(sc => sc.Student).Include(x => x.Course).Where(sc => sc.CourseId == CourseId);
            
        }

        public IEnumerable<StudentCourse> GetAllByStudentId(int StudentId)
        {
            return _context.StudentCourses.Include(sc => sc.Student).Include(sc => sc.Course).Where(sc => sc.StudentId == StudentId).ToList(); 
        }
        public IEnumerable<StudentCourse> GetAllStudentsByAdvisorId(int advisorId)
        {
            return _context.StudentCourses.Include(sc => sc.Student).Include(sc => sc.Course).Where(sc => sc.Student.AdvisorId == advisorId).ToList();
        }



        public StudentCourse? GetById(int Id)
        {
            return _context.StudentCourses.Include(sc => sc.Student).FirstOrDefault(sc => sc.Id == Id);

        }

        public int Update(StudentCourse studentCourse)
        {
            _context.StudentCourses.Update(studentCourse);
            return _context.SaveChanges();
        }
    }
}
