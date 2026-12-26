using dashboard.DAL.Models;

namespace dashboard.PL.services
{
    public class Calculate
    {
            
        public static decimal GetPoints(decimal percentage)
        {
            if (percentage >= 90) return 4.0m;
            if (percentage >= 85) return 3.7m;
            if (percentage >= 80) return 3.3m;
            if (percentage >= 75) return 3.0m;
            if (percentage >= 70) return 2.7m;
            if (percentage >= 65) return 2.3m;
            if (percentage >= 60) return 2.0m;
            if (percentage >= 55) return 1.7m;
            if (percentage >= 50) return 1.0m;
            return 0.0m;
        }

        public static decimal CalculateGpa(List<StudentCourse> studentCourses)
        {
            if (studentCourses == null || studentCourses.Count == 0)
                return 0;

            decimal totalPoints = 0;
            int totalHours = 0;
            decimal MaxGrade = 0;

            foreach (var sc in studentCourses)
            {
                if (sc.Course.Name != null && sc.Course.Name.Contains("English", StringComparison.OrdinalIgnoreCase))
                    continue;
                MaxGrade = sc.Course.MaximumGrade;
                int hours = sc.Course.CreditHours;
                decimal percentage = sc.TotalGrade / MaxGrade * 100;

                totalPoints += GetPoints(percentage) * hours;
                totalHours += hours;
            }

            if (totalHours == 0)
                return 0;

            return Math.Round(totalPoints / totalHours, 2);
        }

        public static string LetterGrade(decimal percentage)
        {
            if (percentage >= 95) return "A+";
            if (percentage >= 90) return "A";
            if (percentage >= 85) return "B+";
            if (percentage >= 80) return "B";
            if (percentage >= 75) return "B-";
            if (percentage >= 70) return "C+";
            if (percentage >= 65) return "C";
            if (percentage >= 60) return "C-";
            if (percentage >= 55) return "D+";
            if (percentage >= 50) return "D";
            return "F";
        }








    }
}