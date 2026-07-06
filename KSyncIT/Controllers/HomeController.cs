using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KSyncIT.Data;
using System.Linq;

namespace KSyncIT.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role == "Parent") return RedirectToAction("MyCabinet", "Residents");
            if (role == "Teacher") return RedirectToAction("MyProfile", "Teachers");

            var today = DateTime.Today;

            ViewBag.StudentCount = _context.Residents.Count();
            ViewBag.TeacherCount = _context.Teachers.Count();
            ViewBag.GroupCount = _context.StudyGroups.Count();
            ViewBag.CourseCount = _context.Courses.Count();

            ViewBag.TodayLessons = _context.Lessons.Count(l => l.StartTime.Date == today);
            ViewBag.TodayConducted = _context.Lessons.Count(l => l.StartTime.Date == today && _context.Attendances.Any(a => a.LessonId == l.Id));

            ViewBag.ActiveTasks = _context.StaffTasks.Count();
            ViewBag.OpenTasks = _context.StaffTasks.Count(t => t.Status != "Выполнено");

            var totalBalance = _context.Residents.Sum(r => (decimal?)r.Balance) ?? 0;
            ViewBag.TotalBalance = totalBalance;
            ViewBag.NegativeBalance = _context.Residents.Count(r => r.Balance < 0);

            var upcomingLessons = _context.Lessons
                .Include(l => l.Teacher)
                .Include(l => l.StudyGroup)
                .Where(l => l.StartTime >= DateTime.Now && l.StartTime.Date <= today.AddDays(7))
                .OrderBy(l => l.StartTime)
                .Take(5)
                .ToList();
            ViewBag.UpcomingLessons = upcomingLessons;

            return View();
        }
        public IActionResult LoginChoice() { return View(); }
    }
}