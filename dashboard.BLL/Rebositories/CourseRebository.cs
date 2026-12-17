using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Rebositories
{
    public class CourseRebository : ICourseRebository
    {

        private readonly DashboardDbContext _context;

        public CourseRebository(DashboardDbContext context)
        {
            _context = context;
        }

        public int AddCourse(Course course)
        {
            _context.Courses.Add(course);

            return _context.SaveChanges(); ;
        }

        public int DeleteCourse(Course course)
        {
            _context.Remove(course);
            return _context.SaveChanges();
        }

        public IEnumerable<Course> GetAllCourses()
        {
            return _context.Courses.ToList();
        }

        public Course? GetCourseById(int id)
        {
            return _context.Courses.Find(id);
        }

        public int UpdateCourse(Course course)
        {
            _context.Courses.Update(course);
            return _context.SaveChanges();
        }

    }
}
