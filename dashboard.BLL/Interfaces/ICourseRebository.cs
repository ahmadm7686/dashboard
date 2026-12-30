using System;
using System.Collections.Generic;
using System.Text;
using dashboard.DAL.Models;

namespace dashboard.BLL.Interfaces
{
    public interface ICourseRebository
    {
        IEnumerable<Course> GetAllCourses();
        IEnumerable<Course> GetCourseByName(string name);
        Course? GetCourseById(int id);
        int AddCourse(Course course);
        int DeleteCourse(Course course);
        int UpdateCourse(Course course);
        int Complete();
    }
}
