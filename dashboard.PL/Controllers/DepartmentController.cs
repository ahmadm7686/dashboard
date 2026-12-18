using dashboard.BLL.Interfaces;
using dashboard.DAL.Models;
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
        public IActionResult Details(int? id)
        {
            if (id == null) { return BadRequest(); }
               

            var department = _departmentRepository.GetDepartmentById(id.Value);

            if (department == null) { return NotFound();}
                
            var Courses = department.Courses;
            return View(Courses);
        }


        public IActionResult StudentList(int? id)
        {
            if (id == null) { return BadRequest(); }

            var StudentCourse = _studentCourseRepository.GetAllByCourseId(id.Value);
            return View(StudentCourse);
        }
        [HttpGet]
        public IActionResult EditGrade(int? Id)
        {
            
            var CourseStudent = _studentCourseRepository.GetById(Id.Value);
            if (CourseStudent == null) { return NotFound(); }
            
            return View(CourseStudent);
        }

        [HttpPost]
        public IActionResult EditGrade(StudentCourse studentCourse)
        {
            int count = _studentCourseRepository.Update(studentCourse);

            if (count > 0)
            {
                return RedirectToAction(
                    nameof(StudentList),
                    new { id = studentCourse.CourseId }
                );
            }

            return View(studentCourse);
        }

        public IActionResult StudentReport(int? Id)
        {
            

            var StudentCourses = _studentCourseRepository.GetAllByStudentId(Id.Value);
        
            

            return View(StudentCourses);
        }








    }
}
