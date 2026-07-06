using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KSyncIT.Data;
using KSyncIT.Models;

namespace KSyncIT.Controllers
{
    public class GroupsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public GroupsController(ApplicationDbContext context) { _context = context; }

        // 1. Список всех групп
        public async Task<IActionResult> Index()
        {
            // Добавляем Include, чтобы подтянуть связанные данные
            var groups = await _context.StudyGroups
                .Include(g => g.Teacher)
                .Include(g => g.Course)
                .Include(g => g.Residents)
                .ToListAsync();
            return View(groups);
        }

        // 2. Страница создания группы (Где выбираем учителя)
        public IActionResult Create()
        {
            ViewBag.Teachers = _context.Teachers.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudyGroup studyGroup, IFormCollection form)
        {
            var days = form["ScheduleDays"].ToList();
            studyGroup.ScheduleDays = days.Count > 0 ? string.Join(",", days) : null;
            _context.Add(studyGroup);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // Страница правки группы (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var group = await _context.StudyGroups.FindAsync(id);
            ViewBag.Teachers = _context.Teachers.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View(group);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, StudyGroup studyGroup, IFormCollection form)
        {
            var existing = await _context.StudyGroups.FindAsync(id);
            if (existing == null) return NotFound();

            var days = form["ScheduleDays"].ToList();
            existing.Name = studyGroup.Name;
            existing.CourseId = studyGroup.CourseId;
            existing.TeacherId = studyGroup.TeacherId;
            existing.ScheduleDays = days.Count > 0 ? string.Join(",", days) : null;
            existing.ScheduleTime = studyGroup.ScheduleTime;
            existing.BranchName = studyGroup.BranchName;
            existing.MaxCapacity = studyGroup.MaxCapacity;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Удаление группы
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var group = await _context.StudyGroups.Include(g => g.Residents).FirstOrDefaultAsync(g => g.Id == id);
            if (group == null) return RedirectToAction(nameof(Index));

            if (group.Residents.Any())
            {
                TempData["Error"] = $"Нельзя удалить группу \"{group.Name}\": в ней {group.Residents.Count} учеников. Сначала переведите или отчислите их.";
                return RedirectToAction(nameof(Index));
            }

            _context.StudyGroups.Remove(group);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Группа удалена.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> CloseGroup(int id)
        {
            var group = await _context.StudyGroups.Include(g => g.Residents).FirstOrDefaultAsync(g => g.Id == id);
            if (group != null)
            {
                foreach (var student in group.Residents)
                {
                    student.Status = "Выпускник"; // Все становятся выпускниками
                }
                _context.StudyGroups.Remove(group); // Удаляем или архивируем группу
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}