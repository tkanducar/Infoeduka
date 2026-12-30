using Infoeduka.Web.Data;
using Infoeduka.Web.Models;
using Infoeduka.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Infoeduka.Web.Controllers
{
    public class CoursesController : Controller
    {
        private readonly InfoedukaDbContext _context;

        public CoursesController(InfoedukaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var courses = _context.Courses.ToList();

            return View(courses);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CourseCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CourseCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Course course = new Course();

            course.Name = model.Name.Trim();

            _context.Courses.Add(course);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
