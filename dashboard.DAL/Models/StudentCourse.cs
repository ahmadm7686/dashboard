using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;
using dashboard.DAL.Data.Configrations;

namespace dashboard.DAL.Models
{
    public abstract class StudentCourse
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int StudentId { get; set; }
        public string? letterGrade { get; set; }
        public bool IsGraded { get; set; }

        public CourseStatus Status { get; set; } = 0;
        public Semester? Semester { get; set; }
        public string? AcademicYear { get; set; }
        public Student Student { get; set; }
        public Course Course { get; set; }

        [NotMapped]
        public abstract decimal TotalGrade { get; }
    }

    public class WrittenStudentCourse : StudentCourse
    {
        
        public decimal TermWork { get; set; }
        
        public decimal MidTerm { get; set; }
       
        public decimal FinalExam { get; set; }

        public override decimal TotalGrade => TermWork + MidTerm + FinalExam;
    }

    public class PracticalStudentCourse : StudentCourse
    {
        public decimal TheoryTermWork { get; set; }
        public decimal PracticalTermWork { get; set; }
        public decimal TheoryMidTerm { get; set; }
        public decimal PracticalMidTerm { get; set; }
        public decimal TheoryFinal { get; set; }
        public decimal PracticalFinal { get; set; }

        public override decimal TotalGrade =>
            TheoryTermWork + PracticalTermWork +
            TheoryMidTerm + PracticalMidTerm +
            TheoryFinal + PracticalFinal;
    }
}


