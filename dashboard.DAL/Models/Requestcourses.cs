using System;
using System.Collections.Generic;
using System.Text;
using dashboard.DAL.Data.Configrations;


namespace dashboard.DAL.Models
{
    public class Requestcourses
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        
        public int CourseId { get; set; }

        public RequestCourseStatus RequestCourseStatus { get; set; } = RequestCourseStatus.InCart;

        public string? RejectionReason { get; set; }

        public Semester? Semester { get; set; }

        public string? AcademicYear { get; set; }

        public Course Course { get; set; }

        public Student Student { get; set; }

    }
}
