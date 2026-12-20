using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Configrations;
using dashboard.DAL.Models;
using dashboard.PL.services;
using Microsoft.AspNetCore.Mvc;


namespace dashboard.PL.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ICourseRebository _courseRebository;
        private readonly IStudentCourseRepository _studentCourseRepository;
        private readonly IDepartmentRepository _departmentRepository;
        public DepartmentController(ICourseRebository courseRebository, IStudentCourseRepository studentCourseRepository, IDepartmentRepository departmentRepository)
        {
            _courseRebository = courseRebository;
            _studentCourseRepository = studentCourseRepository;
            _departmentRepository = departmentRepository;
        }


        public IActionResult Index()
        {
            var departments = _departmentRepository.GetAllDepartments();
            return View(departments);
        }
        public IActionResult Details(int? Deptid)
        {
            if (Deptid == null) { return BadRequest(); }
               

            var department = _departmentRepository.GetDepartmentById(Deptid.Value);

            if (department == null) { return NotFound();}
                
            var Courses = department.Courses;
            return View(Courses);
        }


        public IActionResult StudentList(int? id)
        {
            if (id == null) { return BadRequest(); }


            var StudentsInCourse = _studentCourseRepository.GetAllByCourseId(id.Value);
            foreach (var sc in StudentsInCourse)
            {
                decimal MaxGrade = sc.Course.MaximumGrade;
                int hours = sc.Course.CreditHours;
                decimal percentage = sc.TotalGrade / MaxGrade * 100;

                string letterGrade = Calculate.LetterGrade(percentage);
                sc.letterGrade = letterGrade;
                
            }
            _studentCourseRepository.Complete();


            var Course = _courseRebository.GetCourseById(id.Value);
            if (Course.GradingType == GradingType.Written)
            {
                var written = StudentsInCourse.OfType<WrittenStudentCourse>().ToList();
                return View("WrittenStudentCourseList", written);

            }
            else
            {
                var practical = StudentsInCourse.OfType<PracticalStudentCourse>().ToList();
                return View("PracticalStudentCourseList", practical);

            }
        }
        [HttpGet]
        public IActionResult EditGrade(int? ScId)
        {
            
            var CourseStudent = _studentCourseRepository.GetById(ScId.Value);

            var Course = _courseRebository.GetCourseById(CourseStudent.CourseId);
            if (Course.GradingType == GradingType.Written)
            {
                var written = (WrittenStudentCourse)CourseStudent;
                return View("WrittenStudentCourse", written);
            }
            else
            {
                var practical = (PracticalStudentCourse)CourseStudent;
                return View("PracticalStudentCourse", practical);
            }

            
        }

        [HttpPost]
        public IActionResult EditWrittenGrade(WrittenStudentCourse WstudentCourse)
        {
            int count = _studentCourseRepository.Update(WstudentCourse);

            if (count > 0)
            {
                return RedirectToAction(
                    nameof(StudentList),
                    new { id = WstudentCourse.CourseId }
                );
            }

            return View(WstudentCourse);
        }
        [HttpPost]
        public IActionResult EditPracticalGrade(PracticalStudentCourse PstudentCourse)
        {
            int count = _studentCourseRepository.Update(PstudentCourse);

            if (count > 0)
            {
                return RedirectToAction(
                    nameof(StudentList),
                    new { id = PstudentCourse.CourseId }
                );
            }

            return View(PstudentCourse);
        }


        public IActionResult StudentReport(int? Id)
       {
            

            var StudentCourses = _studentCourseRepository.GetAllByStudentId(Id.Value);

            var Gpa = Calculate.CalculateGpa(StudentCourses.ToList());

            var student = StudentCourses.FirstOrDefault()?.Student;
            student.Gpa = Gpa;

            _studentCourseRepository.Complete();

            ViewData["Gpa"] = Gpa;

            return View(StudentCourses);
        }








    }
}
