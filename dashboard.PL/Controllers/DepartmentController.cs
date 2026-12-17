using dashboard.BLL.Interfaces;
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


    }
}
