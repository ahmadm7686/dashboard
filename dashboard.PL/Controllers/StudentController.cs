using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Configrations;
using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Models;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;

namespace dashboard.PL.Controllers
{
    
    public class StudentController : Controller
    {

        private readonly IStudentRepository _StudentRepository;
        private readonly DashboardDbContext _context;

        public  StudentController(IStudentRepository StudentRepository, DashboardDbContext context)
        {
            _StudentRepository = StudentRepository;
            _context = context; 

        }

        public IActionResult Index()
        {
            var students = _StudentRepository.GetAll();
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {

          int count= _StudentRepository.Add(student);
          if (count > 0)
            {
                TempData["Message"] = "Student Created Successfully";
                return RedirectToAction("Index");
            }

            return View(student);
        }

        public IActionResult Delete(int? id)
        {

            int count = _StudentRepository.Delete(id.Value);
            if (count > 0)
            {
                TempData["Message"] = "Student Deleted Successfully";
                return RedirectToAction("Index");
            }

            return View();
        }

        public IActionResult AddFromFile()
        {
            return View();

        }

        [HttpPost]
        public IActionResult AddFromFile(IFormFile file)
        {
            
            var courses = _context.Courses.ToList();
            if (!courses.Any())
            {
                ViewBag.Error = "مفيش مواد في الداتابيز، ضيف المواد الأول";
                return View();
            }

            // نقرأ الأسماء من ملف الـ Word (كل فقرة = اسم)
            var names = new List<string>();

            using (var stream = file.OpenReadStream())
            using (var doc = WordprocessingDocument.Open(stream, false))
            {
                var paragraphs = doc.MainDocumentPart.Document.Body.Descendants<Paragraph>();

                foreach (var p in paragraphs)
                {
                    var name = p.InnerText.Trim();
                    if (!string.IsNullOrWhiteSpace(name))
                        names.Add(name);
                }
            }

            // آخر StdId موجود
           

            int added = 0, skipped = 0;

            foreach (var name in names)
            {
                // نتخطى الطالب لو الاسم موجود قبل كده
                

                var student = new Student
                {
                    
                    Name = name,
                    CourseGrades = new List<StudentCourse>()
                };

                foreach (var course in courses)
                {
                    if (course.GradingType == GradingType.Written)
                        student.CourseGrades.Add(new WrittenStudentCourse { Course = course });
                    else
                        student.CourseGrades.Add(new PracticalStudentCourse { Course = course });
                }

                _context.Students.Add(student);
                added++;
            }

            _context.SaveChanges();

            ViewBag.Message = $"تم إضافة {added} طالب، وتخطي {skipped}";
            return View();
        }

        //فكره جامدع شيت الدرجات




    }
}
