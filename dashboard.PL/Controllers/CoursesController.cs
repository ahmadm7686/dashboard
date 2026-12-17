using dashboard.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dashboard.PL.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseRebository _coursesRebository;
        private readonly IDepartmentRepository _departmentRepository;
        public CoursesController(ICourseRebository coursesRebository , IDepartmentRepository departmentRepository)
        {
            _coursesRebository = coursesRebository;
            _departmentRepository = departmentRepository;
        }


        public IActionResult Index()
        {
            var courses = _coursesRebository.GetAllCourses();


            return View(courses);
        }





    }
}
