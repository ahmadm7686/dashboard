using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Configrations;
using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Data.Migrations;
using dashboard.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Rebositories
{
    public class RequestCoursesRepository : IRequestCoursesRepository
    {
        private readonly DashboardDbContext _context;

        public RequestCoursesRepository(DashboardDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Requestcourses> GetAllRequestCoursesByAdvisorId(int advisorId)
        {
            return _context.Requestcourses.Include(rc => rc.Student).Include(rc => rc.Course).Where(rc => rc.RequestCourseStatus == RequestCourseStatus.Pending && rc.Student.AdvisorId == advisorId).ToList();
        }

        

        public IEnumerable<Requestcourses> GetAllRequestedCoursesByStudentId(int StudentId)
        {
            return _context.Requestcourses.Include(rc => rc.Course).Where(rc => rc.StudentId == StudentId).ToList(); 
        }

        public Requestcourses GetById(int RequestCourseId)
        {
            return _context.Requestcourses.FirstOrDefault(rc => rc.Id == RequestCourseId);
        }


        public int Add(Requestcourses RequestCourse)
        {
            _context.Requestcourses.Add(RequestCourse);
            
            return _context.SaveChanges();
        }

        public int Update(Requestcourses RequestCourse)
        {
            _context.Requestcourses.Update(RequestCourse);

            return _context.SaveChanges();
        }


        public int Delete(Requestcourses RequestCourse)
        {
            _context.Requestcourses.Remove(RequestCourse);

            return _context.SaveChanges();
        }

       
    }
}
