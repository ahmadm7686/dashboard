using dashboard.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dashboard.PL.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseRebository _coursesRebository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IStudentRepository _studentRepository;

        public CoursesController(ICourseRebository coursesRebository , IDepartmentRepository departmentRepository, IStudentRepository studentRepository)
        {
            _coursesRebository = coursesRebository;
            _departmentRepository = departmentRepository;
            _studentRepository = studentRepository;
        }


        public IActionResult Index()
        {
            var courses = _coursesRebository.GetAllCourses();


            return View(courses);
        }
       /* public IActionResult AddToCart(int? id , int? StudentId)
        {
            var course = _coursesRebository.GetCourseById(id.Value);
            var student = _studentRepository.GetById(StudentId.Value);
            student.RequestCourses.Add(course);
            return View();
        }
       */









    }
}
