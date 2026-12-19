using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.DAL.Models
{
    public class Student
    {
        public int Id { get; set; }

        public int? StdId { get; set; }

        public string? Name { get; set; }

        public List<StudentCourse>? CourseGrades { get; set; }

        public Department? Department { get; set; }

        public decimal? Gpa { get; set; }





    }
}
