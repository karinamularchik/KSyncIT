using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KSyncIT.Data;
using KSyncIT.Models;

namespace KSyncIT.Controllers
{
    public class TeachersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TeachersController(ApplicationDbContext context) { _context = context; }

        // 1. Список сотрудников
        public async Task<IActionResult> Index() => View(await _context.Teachers.ToListAsync());

        // 2. Профиль для Админа
        public async Task<IActionResult> Details(int id)
        {
            var teacher = await PrepareTeacherData(id);
            if (teacher == null) return NotFound();
            return View("MyProfile", teacher);
        }

        // 3. Личный кабинет для Педагога
        public async Task<IActionResult> MyProfile()
        {
            var id = HttpContext.Session.GetInt32("TeacherId");
            if (id == null) return RedirectToAction("LoginChoice", "Home");

            var teacher = await PrepareTeacherData(id.Value);
            if (teacher == null) return NotFound();
            return View(teacher);
        }

        // 4. Печать выписки по зарплате (PDF формат)
        public async Task<IActionResult> PrintSalary(int id)
        {
            var teacher = await PrepareTeacherData(id);
            if (teacher == null) return NotFound();
            return View("PrintSalary", teacher); // Откроет чистый лист для печати
        }

        // --- ВСПОМОГАТЕЛЬНЫЙ МЕТОД ДЛЯ РАСЧЕТА ЗАРПЛАТЫ (Чтобы не дублировать код) ---
        private async Task<Teacher?> PrepareTeacherData(int id)
        {
            var teacher = await _context.Teachers
                .Include(t => t.TeacherRates)
                .Include(t => t.StudyGroups).ThenInclude(g => g.Residents)
                .Include(t => t.StudyGroups).ThenInclude(g => g.Lessons)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null) return null;

            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var allLessons = await _context.Lessons
                .Include(l => l.StudyGroup).ThenInclude(g => g.Residents)
                .Include(l => l.Resident)
                .Where(l => l.TeacherId == id)
                .ToListAsync();

            var groupLessons = await _context.Lessons
                .Include(l => l.StudyGroup).ThenInclude(g => g.Residents)
                .Where(l => l.StudyGroupId != null && l.TeacherId != id)
                .ToListAsync();

            var groupTeacherIds = await _context.StudyGroups
                .Where(g => g.TeacherId == id)
                .Select(g => g.Id)
                .ToListAsync();

            groupLessons = groupLessons.Where(l => groupTeacherIds.Contains(l.StudyGroupId!.Value)).ToList();

            allLessons = allLessons.Concat(groupLessons).Distinct().ToList();

            var lessons = allLessons.Where(l => l.StartTime >= startOfMonth).ToList();

            decimal totalSalary = 0;
            int totalMinutes = 0, groupCount = 0, makeupCount = 0, trialCount = 0;

            var rates = teacher.TeacherRates.ToList();

            foreach (var lesson in lessons)
            {
                if (!_context.Attendances.Any(a => a.LessonId == lesson.Id)) continue;
                int presentCount = _context.Attendances.Count(a => a.LessonId == lesson.Id && a.IsPresent);

                TeacherRate? matchedRate = null;

                if (lesson.LessonType == "Отработка")
                {
                    matchedRate = rates.FirstOrDefault(r => r.LessonType == "Отработка");
                    makeupCount++;
                }
                else if (lesson.LessonType == "Пробник")
                {
                    matchedRate = rates.FirstOrDefault(r => r.LessonType == "Пробник");
                    trialCount++;
                }
                else
                {
                    groupCount++;
                    var groupRates = rates.Where(r => r.LessonType == "Групповой").OrderByDescending(r => r.MinResidents ?? 0).ToList();
                    matchedRate = groupRates.FirstOrDefault(r => (r.MinResidents ?? 0) <= presentCount)
                                 ?? groupRates.LastOrDefault();
                }

                if (matchedRate != null)
                {
                    totalSalary += matchedRate.Amount;
                    totalMinutes += matchedRate.DurationMinutes;
                }
                else
                {
                    totalMinutes += lesson.LessonType == "Пробник" || lesson.LessonType == "Отработка" ? 60 : 120;
                }
            }

            ViewBag.TotalSalary = totalSalary;
            ViewBag.TotalMinutes = totalMinutes;
            ViewBag.GroupCount = groupCount;
            ViewBag.MakeupCount = makeupCount;
            ViewBag.TrialCount = trialCount;

            ViewBag.UpcomingLessons = allLessons
                .Where(l => l.StartTime.Date >= DateTime.Today)
                .OrderBy(l => l.StartTime)
                .Take(6)
                .ToList();

            return teacher;
        }

        // 5. Реестр уроков (Обычный вид)
        public async Task<IActionResult> Registry(int id)
        {
            var lessons = await GetConductedLessons(id);
            var teacher = await _context.Teachers.FindAsync(id);
            ViewBag.TeacherName = teacher?.FullName;
            return View(lessons);
        }

        // 6. Реестр уроков (Печать в PDF)
        public async Task<IActionResult> PrintRegistry(int id)
        {
            var lessons = await GetConductedLessons(id);
            var teacher = await _context.Teachers.FindAsync(id);
            ViewBag.TeacherName = teacher?.FullName;
            return View("PrintRegistry", lessons);
        }

        private async Task<List<Lesson>> GetConductedLessons(int id)
        {
            var byTeacherId = await _context.Lessons
                .Include(l => l.StudyGroup)
                .Where(l => l.TeacherId == id && _context.Attendances.Any(a => a.LessonId == l.Id))
                .ToListAsync();

            var groupTeacherIds = await _context.StudyGroups
                .Where(g => g.TeacherId == id)
                .Select(g => g.Id)
                .ToListAsync();

            var byGroupId = await _context.Lessons
                .Include(l => l.StudyGroup)
                .Where(l => l.StudyGroupId != null && l.TeacherId != id && _context.Attendances.Any(a => a.LessonId == l.Id))
                .ToListAsync();

            byGroupId = byGroupId.Where(l => groupTeacherIds.Contains(l.StudyGroupId!.Value)).ToList();

            return byTeacherId.Concat(byGroupId).Distinct().OrderByDescending(l => l.StartTime).ToList();
        }

        // --- УПРАВЛЕНИЕ СТАВКАМИ ---
        [HttpPost]
        public async Task<IActionResult> AddRate(int teacherId, string name, string lessonType, int duration, decimal amount, int? minRes)
        {
            _context.TeacherRates.Add(new TeacherRate { TeacherId = teacherId, Name = name, LessonType = lessonType, DurationMinutes = duration, Amount = amount, MinResidents = minRes > 0 ? minRes : null });
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = teacherId });
        }

        [HttpPost]
        public async Task<IActionResult> EditRate(int rateId, string name, string lessonType, int duration, decimal amount, int? minRes)
        {
            var rate = await _context.TeacherRates.FindAsync(rateId);
            if (rate != null)
            {
                rate.Name = name; rate.LessonType = lessonType; rate.DurationMinutes = duration; rate.Amount = amount; rate.MinResidents = minRes;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Details", new { id = rate?.TeacherId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRate(int rateId)
        {
            var rate = await _context.TeacherRates.FindAsync(rateId);
            if (rate != null)
            {
                int teacherId = rate.TeacherId;
                _context.TeacherRates.Remove(rate);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", new { id = teacherId });
            }
            return RedirectToAction("Index");
        }

        // --- CRUD СОТРУДНИКОВ ---
        [HttpGet] public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult> Create(Teacher teacher, string email, string password)
        {
            teacher.Email = email;
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
            _context.Users.Add(new User { Email = email, Password = password ?? "123", Role = "Teacher", TeacherId = teacher.Id });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet] public async Task<IActionResult> Edit(int? id) => View(await _context.Teachers.FindAsync(id));
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Teacher teacher)
        {
            _context.Update(teacher);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}