using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.DAL.Models
{
    public class Department
    {
        public int Id { get; set; }

        public string ?Name { get; set; }

        public List<Course>? Courses { get; set; }

        public List<Instractor>? Instractors { get; set; }
        public List<Student>? Students { get; set; }


    }
}
