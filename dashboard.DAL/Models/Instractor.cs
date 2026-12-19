using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.DAL.Models
{
    public class Instractor
    {
        public int Id { get; set; }

        public int? StdId { get; set; }

        public string? Name { get; set; }

        public List<Course>? Courses { get; set; }

        public Department? Department { get; set; }

    }
}
