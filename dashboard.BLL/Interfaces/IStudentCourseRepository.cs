using dashboard.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Interfaces
{
    public interface IStudentCourseRepository
    {
        IEnumerable<StudentCourse> GetAllByCourseId(int CourseId);
        IEnumerable<StudentCourse> GetAllByStudentId(int StudentId);
        StudentCourse? GetById(int Id);
        int Update(StudentCourse studentCourse);
        int Complete();



    }
}
