using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.DAL.Models
{
    public class Week
    {
        public int Id { get; set; }
        public int? Number { get; set; }

        public int CourseId { get; set; }
        public Course? course { get; set; }
        public List<string>? PdfNames { get; set; }




    }
}
