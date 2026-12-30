using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Configrations;
using dashboard.DAL.Data.Migrations;
using dashboard.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace dashboard.PL.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseRebository _coursesRebository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentCourseRepository _StudentCourseRepository;
        private readonly IRequestCoursesRepository _RequestCoursesRebository;

        public CoursesController(ICourseRebository coursesRebository, IDepartmentRepository departmentRepository, IStudentRepository studentRepository, IStudentCourseRepository StudentCourseRepository, IRequestCoursesRepository RequestCoursesRebository)
        {
            _coursesRebository = coursesRebository;
            _departmentRepository = departmentRepository;
            _studentRepository = studentRepository;
            _StudentCourseRepository = StudentCourseRepository;
            _RequestCoursesRebository = RequestCoursesRebository;
        }


        public IActionResult Index(string? search)
        {

            IEnumerable<Course> Courses;

            if (!string.IsNullOrEmpty(search))
            {
                Courses = _coursesRebository.GetCourseByName(search);
                
            }
            else
            {
                Courses = _coursesRebository.GetAllCourses();
            }


            


            return View(Courses);
        }

        public IActionResult AddToCart(int CourseId, int StudentId)
        {
            var course = _coursesRebository.GetCourseById(CourseId);
            var student = _studentRepository.GetById(StudentId);

            int credits = 0;
            bool Flag = false;

            foreach (var requestCourse in student.RequestCourses)
            {
                if (requestCourse.CourseId == course.Id&&requestCourse.RequestCourseStatus != RequestCourseStatus.Rejected)
                {
                    TempData["Message"] = "Course already added to cart.";
                    return RedirectToAction("Index");
                }
                else if (requestCourse.CourseId == course.Id && requestCourse.RequestCourseStatus == RequestCourseStatus.Rejected)
                {
                    Flag = true;

                    credits += requestCourse.Course.CreditHours;

                }
                else if (!requestCourse.Course.Name.Contains("English") && requestCourse.RequestCourseStatus !=RequestCourseStatus.Rejected)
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

            if (Flag)
            {
                if (course.CreditHours <= 18)
                {
                    var rejectedCourse = student.RequestCourses.FirstOrDefault(rc => rc.CourseId == course.Id && rc.RequestCourseStatus == RequestCourseStatus.Rejected);
                    rejectedCourse.RequestCourseStatus = RequestCourseStatus.InCart;
                    int Count = _RequestCoursesRebository.Update(rejectedCourse);
                    TempData["Message"] = "Course added to cart successfully.";
                }
            }

            else if (course.Name.Contains("English") ||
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
                if (requestCourse.CourseId == course.Id && requestCourse.RequestCourseStatus == RequestCourseStatus.InCart)
                {
                    _RequestCoursesRebository.Delete(requestCourse);
                    TempData["Message"] = "Course removed from cart successfully.";
                    break;
                }
                else
                {
                    TempData["Message"] = "Invlid request.";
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

            var pendingCourses = _RequestCoursesRebository.GetAllRequestCoursesByAdvisorId(AdvisorId);
            ViewBag.AdvisorId = AdvisorId;


            return View(pendingCourses);
        }
        public IActionResult AdvisorStudents(int AdvisorId)
        {
            var StudentCourses = _StudentCourseRepository.GetAllStudentsByAdvisorId(AdvisorId);

            return View(StudentCourses);
        }

        public IActionResult Approve(int RequestCourseId, int AdvisorId)
        {
            var requestCourse = _RequestCoursesRebository.GetById(RequestCourseId);
            requestCourse.RequestCourseStatus = RequestCourseStatus.Registered;
            _RequestCoursesRebository.Update(requestCourse);
            return RedirectToAction(nameof(AdvisorView), new { AdvisorId = AdvisorId });

        }

        public IActionResult Reject(int RequestCourseId, int AdvisorId , string RejectionReason)
        {
            var requestCourse = _RequestCoursesRebository.GetById(RequestCourseId);
            requestCourse.RequestCourseStatus = RequestCourseStatus.Rejected;
            requestCourse.RejectionReason = RejectionReason;
            
            _RequestCoursesRebository.Update(requestCourse);
            return RedirectToAction(nameof(AdvisorView), new {  AdvisorId = AdvisorId });
        }

        public IActionResult StudentProfile(int StudentId)
        {
            var studentCourses = _StudentCourseRepository.GetAllByStudentId(StudentId);
           
            return View(studentCourses);
        }

        public IActionResult RequestedCoursesDetails(int StudentId)
        {
            var students = _RequestCoursesRebository.GetAllRequestedCoursesByStudentId(StudentId);   
            return View(students);
        }

        public IActionResult DropCourse(int RequestedCourseId, int StudentId)
        {
            var RequestCourse = _RequestCoursesRebository.GetById(RequestedCourseId);
            if(RequestCourse.RequestCourseStatus == RequestCourseStatus.Registered)
            {
                _RequestCoursesRebository.Delete(RequestCourse);
                TempData["Message"] = "Course dropped successfully.";
            }
            else
            {
                TempData["Message"] = "Cannot drop course. It is not registered.";
            }
            return RedirectToAction(nameof(RequestedCoursesDetails), new { StudentId = StudentId });
        }








    }

}
