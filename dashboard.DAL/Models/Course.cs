using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.DAL.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int? InstractorId { get; set; }
        public Instractor? Instractor { get; set; }
        public List<StudentCourse>? students { get; set; }

        public List<Week>? Weeks { get; set; }

    }
}
