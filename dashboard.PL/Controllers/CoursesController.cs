using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Configrations;
using dashboard.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace dashboard.PL.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseRebository _coursesRebository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IRequestCoursesRepository _RequestCoursesRebository;

        public CoursesController(ICourseRebository coursesRebository, IDepartmentRepository departmentRepository, IStudentRepository studentRepository, IRequestCoursesRepository RequestCoursesRebository)
        {
            _coursesRebository = coursesRebository;
            _departmentRepository = departmentRepository;
            _studentRepository = studentRepository;
            _RequestCoursesRebository = RequestCoursesRebository;
        }


        public IActionResult Index()
        {
            var courses = _coursesRebository.GetAllCourses();



            return View(courses);
        }

        public IActionResult AddToCart(int CourseId, int StudentId)
        {
            var course = _coursesRebository.GetCourseById(CourseId);
            var student = _studentRepository.GetById(StudentId);

            int credits = 0;

            foreach (var requestCourse in student.RequestCourses)
            {
                if (requestCourse.CourseId == course.Id)
                {
                    TempData["Message"] = "Course already added to cart.";
                    return RedirectToAction("Index");
                }
                else if (!requestCourse.Course.Name.Contains("English"))
                {
                    credits += requestCourse.Course.CreditHours;
                }

            }

            var Requestcourses = new Requestcourses
            {
                CourseId = course.Id,
                StudentId = student.Id,
                RequestCourseStatus = RequestCourseStatus.InCart
            };


            if (course.Name.Contains("English") ||
                credits + course.CreditHours <= 18)
            {
                _RequestCoursesRebository.Add(Requestcourses);
                TempData["Message"] = "Course added to cart successfully.";

            }
            else
            {
                TempData["Message"] = "Cannot add course. Credit limit exceeded.";
            }

            return RedirectToAction("Index");

        }

        public IActionResult RemoveFromCart(int CourseId, int StudentId)
        {
            var course = _coursesRebository.GetCourseById(CourseId);
            var student = _studentRepository.GetById(StudentId);
            if (!student.RequestCourses.Any())
            {
                TempData["Message"] = "Cart is empty.";
                return RedirectToAction("Index");
            }
            foreach (var requestCourse in student.RequestCourses)
            {
                if (requestCourse.CourseId == course.Id)
                {
                    _RequestCoursesRebository.Delete(requestCourse);
                    TempData["Message"] = "Course removed from cart successfully.";
                    break;
                }
                else
                {
                    TempData["Message"] = "Course not in cart.";
                }
            }
            return RedirectToAction("Index");
        }

        public IActionResult Register(int StudentId)
        {
            var student = _studentRepository.GetById(StudentId);

            if (student.RequestCourses.Any())
            {
                foreach (var requestCourse in student.RequestCourses)
                {
                    if (requestCourse.RequestCourseStatus == RequestCourseStatus.InCart)
                    {
                        requestCourse.RequestCourseStatus = RequestCourseStatus.Pending;
                        int Count = _RequestCoursesRebository.Update(requestCourse);
                        if (Count > 0)
                        {
                            TempData["Message"] = "you Have Registered Successfully.";

                        }
                    }
                    else
                    {
                        TempData["Message"] = "No courses in cart to register.";


                    }

                }
            }
            return RedirectToAction("Index");

        }


        public IActionResult AdvisorView(int AdvisorId)
        {

            var pendingCourses = _RequestCoursesRebository.GetAllByAdvisorId(AdvisorId);


            return View(pendingCourses);
        }
    }

}
