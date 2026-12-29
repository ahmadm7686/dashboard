using dashboard.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Interfaces
{
    public interface IRequestCoursesRepository
    {
        IEnumerable<Requestcourses> GetAllRequestCoursesByAdvisorId(int advisorId);
        IEnumerable<Requestcourses> GetAllRequestedCoursesByStudentId(int StudentId);
        Requestcourses GetById(int RequestCourseId);

        int Add(Requestcourses RequestCourse);
        int Delete(Requestcourses RequestCourse);
        int Update(Requestcourses RequestCourse);
        

    }

}
