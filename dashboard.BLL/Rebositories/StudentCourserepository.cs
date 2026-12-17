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
        public IEnumerable<StudentCourse> GetAllByCourseId(int CourseId)
        {
            return _context.StudentCourse.Include(sc => sc.Student).Where(sc => sc.CourseId == CourseId);
            
        }
    }
}
