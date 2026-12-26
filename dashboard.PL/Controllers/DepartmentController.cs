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


        // Save = studentCourse واحد ، Save All = قائمة rows
        // studentCourse is { Id: > 0 } معناها: موجود وفيه Id حقيقي (عشان courseId ميتحسبش كطالب)

        [HttpPost]
        public IActionResult SaveAllWritten(int courseId, List<WrittenStudentCourse>? rows, WrittenStudentCourse? studentCourse)
        {
            var toSave = studentCourse is { Id: > 0 }
                ? new List<WrittenStudentCourse> { studentCourse }
                : rows ?? new List<WrittenStudentCourse>();

            foreach (var sc in toSave)
                _studentCourseRepository.Update(sc);

            TempData["Message"] = toSave.Count == 0
                ? "لم يتم العثور على درجات للحفظ"
                : $"تم حفظ درجات {toSave.Count} طالب";

            return RedirectToAction(nameof(StudentList), new { id = courseId });
        }

        [HttpPost]
        public IActionResult SaveAllPractical(int courseId, List<PracticalStudentCourse>? rows, PracticalStudentCourse? studentCourse)
        {
            var toSave = studentCourse is { Id: > 0 }
                ? new List<PracticalStudentCourse> { studentCourse }
                : rows ?? new List<PracticalStudentCourse>();

            foreach (var sc in toSave)
                _studentCourseRepository.Update(sc);

            TempData["Message"] = toSave.Count == 0
                ? "لم يتم العثور على درجات للحفظ"
                : $"تم حفظ درجات {toSave.Count} طالب";

            return RedirectToAction(nameof(StudentList), new { id = courseId });
        }














    }
}
