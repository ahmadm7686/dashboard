using dashboard.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Interfaces
{
    public interface IRequestCoursesRepository
    {
        IEnumerable<Requestcourses> GetAllByAdvisorId(int advisorId);
        int Add(Requestcourses RequestCourse);
        int Delete(Requestcourses RequestCourse);
        int Update(Requestcourses RequestCourse);

    }

}
