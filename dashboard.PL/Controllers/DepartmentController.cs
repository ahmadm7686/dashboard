using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Configrations;
using dashboard.DAL.Models;
using dashboard.PL.services;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = "Admin,Control")]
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
            if (id == null) return BadRequest();

            var studentsInCourse = _studentCourseRepository.GetAllByCourseId(id.Value).ToList();

            foreach (var sc in studentsInCourse)
            {
                // لسه ما اترصدلوش: من غير تقدير
                if (!sc.IsGraded && sc.TotalGrade == 0)
                {
                    sc.letterGrade = "-";
                    continue;
                }

                decimal percentage = sc.Course.MaximumGrade > 0
                    ? sc.TotalGrade / sc.Course.MaximumGrade * 100
                    : 0;

                bool isEnglish = sc.Course.Name != null &&
                    sc.Course.Name.Contains("English", StringComparison.OrdinalIgnoreCase);

                sc.letterGrade = isEnglish
                    ? Calculate.LetterGrade_50(percentage)
                    : Calculate.LetterGrade(percentage);
            }

            _studentCourseRepository.Complete();

            var course = _courseRebository.GetCourseById(id.Value);

            if (course.GradingType == GradingType.Written)
                return View("WrittenStudentCourseList",
                    studentsInCourse.OfType<WrittenStudentCourse>().ToList());

            return View("PracticalStudentCourseList",
                studentsInCourse.OfType<PracticalStudentCourse>().ToList());
        }

        [HttpGet]
        public IActionResult StudentReport(int? Id)
        {
            if (Id == null) return BadRequest();

            var studentCourses = _studentCourseRepository.GetAllByStudentId(Id.Value).ToList();
            var student = studentCourses.FirstOrDefault()?.Student;
            if (student == null) return NotFound();

            // المواد اللي لسه ما اترصدتش ما تدخلش في الـ GPA
            var graded = studentCourses.Where(x => x.IsGraded || x.TotalGrade > 0).ToList();
            var gpa = graded.Any() ? Calculate.CalculateGpa(graded) : 0;

            student.Gpa = gpa;
            _studentCourseRepository.Complete();

            ViewData["Gpa"] = gpa;
            return View(studentCourses);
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
