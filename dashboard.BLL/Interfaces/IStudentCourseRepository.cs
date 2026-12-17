using dashboard.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Interfaces
{
    public interface IStudentCourseRepository
    {
        IEnumerable<StudentCourse> GetAllByCourseId(int CourseId);


    }
}
