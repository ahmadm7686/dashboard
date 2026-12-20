using dashboard.DAL.Data.Configrations;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.DAL.Models
{
    public class Course
    {
        public int Id { get; set; }
       
        public string? Name { get; set; }
        public string? Code { get; set; }
        public decimal MaximumGrade { get; set; }
        public decimal MinimumGrade { get; set; }
        public int MaxTermWork { get; set; }
        public int MaxPracticalTermWork { get; set; }
        public int MaxMidTerm { get; set; }
        public int MaxPracticalMidTerm { get; set; }
        public int MaxFinalExam { get; set; }
        public int MaxPracticalFinalExam { get; set; }
        public GradingType GradingType { get; set; }
        public int CreditHours { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int? InstractorId { get; set; }
        public Instractor? Instractor { get; set; }
        public List<StudentCourse>? students { get; set; }

        public List<Week>? Weeks { get; set; }

    }
}
