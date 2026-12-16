using dashboard.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dashboard.PL.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseRebository _coursesRebository;
        public CoursesController(ICourseRebository coursesRebository ) 
        {
            _coursesRebository = coursesRebository;
        }


        public IActionResult Index()
        {
            var courses = _coursesRebository.GetAllCourses();


            return View(courses);
        }





    }
}
