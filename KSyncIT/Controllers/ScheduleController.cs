using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KSyncIT.Data;
using KSyncIT.Models;

namespace KSyncIT.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ScheduleController(ApplicationDbContext context) { _context = context; }

        private static readonly Dictionary<string, DayOfWeek> DayMap = new()
        {
            { "Пн", DayOfWeek.Monday },
            { "Вт", DayOfWeek.Tuesday },
            { "Ср", DayOfWeek.Wednesday },
            { "Чт", DayOfWeek.Thursday },
            { "Пт", DayOfWeek.Friday },
            { "Сб", DayOfWeek.Saturday }
        };

        private async Task GenerateScheduledLessonsForDate(DateTime date)
        {
            var groups = await _context.StudyGroups
                .Where(g => g.ScheduleDays != null && g.ScheduleTime != null && g.BranchName != null)
                .ToListAsync();

            foreach (var group in groups)
            {
                var days = group.ScheduleDays!.Split(',', StringSplitOptions.RemoveEmptyEntries);
                var dayName = days.FirstOrDefault(d => DayMap.ContainsKey(d) && DayMap[d] == date.DayOfWeek);
                if (dayName == null) continue;

                var lessonTime = date.Date + group.ScheduleTime!.Value;

                var exists = await _context.Lessons.AnyAsync(l =>
                    l.StudyGroupId == group.Id &&
                    l.StartTime == lessonTime &&
                    l.LessonType == "Групповой");

                if (!exists)
                {
                    _context.Lessons.Add(new Lesson
                    {
                        StartTime = lessonTime,
                        BranchName = group.BranchName,
                        LessonType = "Групповой",
                        StudyGroupId = group.Id,
                        TeacherId = group.TeacherId
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IActionResult> Index(DateTime? date)
        {
            DateTime selectedDate = date ?? DateTime.Today;
            ViewBag.SelectedDate = selectedDate;

            await GenerateScheduledLessonsForDate(selectedDate);

            var role = HttpContext.Session.GetString("UserRole");
            var teacherId = HttpContext.Session.GetInt32("TeacherId");

            var query = _context.Lessons
                .Include(l => l.StudyGroup).ThenInclude(g => g.Residents)
                .Include(l => l.Teacher)
                .AsQueryable();
            query = query.Where(l => l.StartTime.Date == selectedDate.Date);

            if (role == "Teacher" && teacherId != null)
            {
                query = query.Where(l => l.TeacherId == teacherId || (l.StudyGroupId != null && l.StudyGroup!.TeacherId == teacherId));
            }

            var lessons = await query.ToListAsync();

            if (role == "Teacher" || role == "Parent")
            {
                lessons = lessons.Where(l =>
                    l.LessonType == "Пробник" ||
                    l.ResidentId != null ||
                    (l.StudyGroup != null && l.StudyGroup.Residents.Count >= 3)
                ).ToList();
            }

            var lessonIds = lessons.Select(l => l.Id).ToList();
            var attendanceCounts = await _context.Attendances
                .Where(a => lessonIds.Contains(a.LessonId))
                .GroupBy(a => a.LessonId)
                .Select(g => new { LessonId = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.AttendanceCounts = attendanceCounts.ToDictionary(x => x.LessonId, x => x.Count);

            var trialLessonIds = lessons.Where(l => l.LessonType == "Пробник").Select(l => l.Id).ToList();
            var trialCounts = await _context.TrialClients
                .Where(tc => trialLessonIds.Contains(tc.LessonId))
                .GroupBy(tc => tc.LessonId)
                .Select(g => new { LessonId = g.Key, Count = g.Count() })
                .ToListAsync();
            ViewBag.TrialCounts = trialCounts.ToDictionary(x => x.LessonId, x => x.Count);

            return View(lessons);
        }

        [HttpGet]
        public async Task<IActionResult> MarkLesson(int id)
        {
            var lesson = await _context.Lessons
                .Include(l => l.StudyGroup).ThenInclude(g => g.Residents)
                .Include(l => l.Resident)
                .Include(l => l.Teacher)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lesson == null) return NotFound();

            if (lesson.StartTime.Date != DateTime.Today)
            {
                TempData["Error"] = "Проведение уроков доступно только в день занятия!";
                return RedirectToAction("Index", new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
            }

            if (lesson.LessonType != "Пробник" && lesson.StudyGroup != null && lesson.StudyGroup.Residents.Count < 3)
            {
                TempData["Error"] = $"Нельзя провести урок: в группе \"{lesson.StudyGroup.Name}\" только {lesson.StudyGroup.Residents.Count} чел. (минимум 3).";
                return RedirectToAction("Index", new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
            }

            if (lesson.LessonType == "Пробник")
            {
                ViewBag.TrialClients = await _context.TrialClients
                    .Where(tc => tc.LessonId == id)
                    .ToListAsync();
            }

            ViewBag.ExistingAttendances = await _context.Attendances
                .Where(a => a.LessonId == id)
                .ToListAsync();

            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Manager")
            {
                ViewBag.Teachers = await _context.Teachers.OrderBy(t => t.FullName).ToListAsync();
            }

            return View(lesson);
        }

        [HttpGet]
        public async Task<IActionResult> EditLesson(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return NotFound();

            ViewBag.Groups = _context.StudyGroups.ToList();
            ViewBag.Residents = _context.Residents.OrderBy(r => r.FullName).ToList();
            ViewBag.Teachers = _context.Teachers.OrderBy(t => t.FullName).ToList();
            ViewBag.TrialClients = await _context.TrialClients.Where(tc => tc.LessonId == id).ToListAsync();

            return View(lesson);
        }

        [HttpPost]
        public async Task<IActionResult> EditLesson(int id, Lesson updatedLesson, IFormCollection form)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return NotFound();

            var locationConflict = await _context.Lessons
                .AnyAsync(l => l.Id != id && l.StartTime == updatedLesson.StartTime && l.BranchName == updatedLesson.BranchName);

            var teacherConflict = await _context.Lessons
                .AnyAsync(l => l.Id != id && l.StartTime == updatedLesson.StartTime && l.TeacherId == updatedLesson.TeacherId);

            if (locationConflict || teacherConflict)
            {
                string msg = locationConflict
                    ? $"КОНФЛИКТ: локация \"{updatedLesson.BranchName}\" занята на {updatedLesson.StartTime:dd.MM.yyyy HH:mm}!"
                    : $"КОНФЛИКТ: педагог уже занят на {updatedLesson.StartTime:dd.MM.yyyy HH:mm}!";
                TempData["Error"] = msg;
                ViewBag.Groups = _context.StudyGroups.ToList();
                ViewBag.Residents = _context.Residents.OrderBy(r => r.FullName).ToList();
                ViewBag.Teachers = _context.Teachers.OrderBy(t => t.FullName).ToList();
                ViewBag.TrialClients = await _context.TrialClients.Where(tc => tc.LessonId == id).ToListAsync();
                return View(updatedLesson);
            }

            lesson.StartTime = updatedLesson.StartTime;
            lesson.BranchName = updatedLesson.BranchName;
            lesson.LessonType = updatedLesson.LessonType;
            lesson.TeacherId = updatedLesson.TeacherId;
            lesson.StudyGroupId = updatedLesson.LessonType == "Групповой" ? updatedLesson.StudyGroupId : null;
            lesson.ResidentId = updatedLesson.LessonType == "Отработка" ? updatedLesson.ResidentId : null;

            if (lesson.LessonType == "Пробник")
            {
                var existingClients = await _context.TrialClients.Where(tc => tc.LessonId == id).ToListAsync();
                _context.TrialClients.RemoveRange(existingClients);

                var childNames = form.Where(k => k.Key.StartsWith("trialChildName_")).OrderBy(k => k.Key).ToList();
                foreach (var entry in childNames)
                {
                    string idx = entry.Key.Split('_').Last();
                    string childName = form[$"trialChildName_{idx}"].ToString();
                    string parentName = form[$"trialParentName_{idx}"].ToString();
                    string parentPhone = form[$"trialParentPhone_{idx}"].ToString();

                    if (!string.IsNullOrWhiteSpace(childName) && !string.IsNullOrWhiteSpace(parentName) && !string.IsNullOrWhiteSpace(parentPhone))
                    {
                        _context.TrialClients.Add(new TrialClient
                        {
                            LessonId = id,
                            ChildFullName = childName,
                            ParentName = parentName,
                            ParentPhone = parentPhone
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Урок обновлён.";
            return RedirectToAction("Index", new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
        }

        [HttpPost]
        public async Task<IActionResult> ChangeTeacher(int lessonId, int teacherId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            var lesson = await _context.Lessons.FindAsync(lessonId);
            if (lesson == null) return NotFound();

            var teacherConflict = await _context.Lessons
                .AnyAsync(l => l.Id != lessonId && l.StartTime == lesson.StartTime && l.TeacherId == teacherId);

            if (teacherConflict)
            {
                TempData["Error"] = "КОНФЛИКТ: этот педагог уже занят в это время!";
                return RedirectToAction("Index", new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
            }

            lesson.TeacherId = teacherId;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Педагог успешно заменён.";
            return RedirectToAction("Index", new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLesson(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return NotFound();

            var attendances = await _context.Attendances.Where(a => a.LessonId == id).ToListAsync();
            if (attendances.Any())
            {
                foreach (var att in attendances)
                {
                    var student = await _context.Residents.FindAsync(att.ResidentId);
                    if (student != null) student.Balance += att.PriceAtMoment;
                }
                _context.Attendances.RemoveRange(attendances);
            }

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Урок отменён и удалён из расписания.";
            return RedirectToAction("Index", new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
        }

        [HttpGet]
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            ViewBag.Groups = _context.StudyGroups.ToList();
            ViewBag.Residents = _context.Residents.OrderBy(r => r.FullName).ToList();
            ViewBag.Teachers = _context.Teachers.OrderBy(t => t.FullName).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Lesson lesson, IFormCollection form)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            if (lesson.StartTime == default(DateTime))
            {
                TempData["Error"] = "Дата не указана или в неверном формате.";
                ViewBag.Groups = _context.StudyGroups.ToList();
                ViewBag.Residents = _context.Residents.OrderBy(r => r.FullName).ToList();
                ViewBag.Teachers = _context.Teachers.OrderBy(t => t.FullName).ToList();
                return View(lesson);
            }

            if (string.IsNullOrEmpty(lesson.LessonType))
            {
                TempData["Error"] = "Тип занятия не выбран.";
                ViewBag.Groups = _context.StudyGroups.ToList();
                ViewBag.Residents = _context.Residents.OrderBy(r => r.FullName).ToList();
                ViewBag.Teachers = _context.Teachers.OrderBy(t => t.FullName).ToList();
                return View(lesson);
            }

            if (string.IsNullOrEmpty(lesson.BranchName))
            {
                TempData["Error"] = "Локация не выбрана.";
                ViewBag.Groups = _context.StudyGroups.ToList();
                ViewBag.Residents = _context.Residents.OrderBy(r => r.FullName).ToList();
                ViewBag.Teachers = _context.Teachers.OrderBy(t => t.FullName).ToList();
                return View(lesson);
            }

            if (lesson.TeacherId == null || lesson.TeacherId == 0)
            {
                TempData["Error"] = "Педагог не выбран.";
                ViewBag.Groups = _context.StudyGroups.ToList();
                ViewBag.Residents = _context.Residents.OrderBy(r => r.FullName).ToList();
                ViewBag.Teachers = _context.Teachers.OrderBy(t => t.FullName).ToList();
                return View(lesson);
            }

            TempData["Success"] = $"Данные OK: тип={lesson.LessonType}, время={lesson.StartTime}, локация={lesson.BranchName}, педагог={lesson.TeacherId}, группа={lesson.StudyGroupId}, ученик={lesson.ResidentId}";

            var locationConflict = await _context.Lessons
                .AnyAsync(l => l.StartTime == lesson.StartTime && l.BranchName == lesson.BranchName);

            var teacherConflict = await _context.Lessons
                .AnyAsync(l => l.StartTime == lesson.StartTime && l.TeacherId == lesson.TeacherId);

            if (locationConflict || teacherConflict)
            {
                string msg = locationConflict
                    ? $"КОНФЛИКТ: локация \"{lesson.BranchName}\" занята на {lesson.StartTime:dd.MM.yyyy HH:mm}!"
                    : $"КОНФЛИКТ: педагог уже занят на {lesson.StartTime:dd.MM.yyyy HH:mm}!";
                TempData["Error"] = msg;
                ViewBag.Groups = _context.StudyGroups.ToList();
                ViewBag.Residents = _context.Residents.OrderBy(r => r.FullName).ToList();
                ViewBag.Teachers = _context.Teachers.OrderBy(t => t.FullName).ToList();
                return View(lesson);
            }

            if (lesson.LessonType == "Отработка")
            {
                lesson.StudyGroupId = null;
            }

            if (lesson.LessonType == "Пробник")
            {
                lesson.StudyGroupId = null;
                lesson.ResidentId = null;

                _context.Add(lesson);
                await _context.SaveChangesAsync();

                var childNames = form.Where(k => k.Key.StartsWith("trialChildName_")).OrderBy(k => k.Key).ToList();
                for (int i = 0; i < childNames.Count; i++)
                {
                    string idx = childNames[i].Key.Split('_').Last();
                    string childName = form[$"trialChildName_{idx}"].ToString();
                    string parentName = form[$"trialParentName_{idx}"].ToString();
                    string parentPhone = form[$"trialParentPhone_{idx}"].ToString();

                    if (!string.IsNullOrWhiteSpace(childName) && !string.IsNullOrWhiteSpace(parentName) && !string.IsNullOrWhiteSpace(parentPhone))
                    {
                        _context.TrialClients.Add(new TrialClient
                        {
                            LessonId = lesson.Id,
                            ChildFullName = childName,
                            ParentName = parentName,
                            ParentPhone = parentPhone
                        });
                    }
                }
                await _context.SaveChangesAsync();
            }
            else
            {
                _context.Add(lesson);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
        }

        [HttpPost]
        public async Task<IActionResult> SaveAttendance(int lessonId, int[] studentIds, IFormCollection form)
        {
            var lesson = await _context.Lessons
                .Include(l => l.StudyGroup).ThenInclude(g => g.Residents)
                .FirstOrDefaultAsync(l => l.Id == lessonId);
            if (lesson == null) return NotFound();

            if (lesson.StartTime.Date != DateTime.Today)
            {
                TempData["Error"] = "Проведение уроков доступно только в день занятия!";
                return RedirectToAction("Index", new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
            }

            if (lesson.LessonType != "Пробник" && lesson.StudyGroup != null && lesson.StudyGroup.Residents.Count < 3)
            {
                TempData["Error"] = $"Нельзя провести урок: в группе \"{lesson.StudyGroup.Name}\" только {lesson.StudyGroup.Residents.Count} чел. (минимум 3).";
                return RedirectToAction("Index", new { date = lesson.StartTime.ToString("yyyy-MM-dd") });
            }

            // Пробный урок — сохраняем Attendance по каждому TrialClient
            if (lesson.LessonType == "Пробник")
            {
                var trialAttendances = await _context.Attendances
                    .Where(a => a.LessonId == lessonId)
                    .ToListAsync();

                if (trialAttendances.Any())
                {
                    _context.Attendances.RemoveRange(trialAttendances);
                    await _context.SaveChangesAsync();
                }

                var trialClients = await _context.TrialClients
                    .Where(tc => tc.LessonId == lessonId)
                    .ToListAsync();

                foreach (var tc in trialClients)
                {
                    string checkKey = "trialCheck_" + tc.Id;
                    bool isPresent = form.ContainsKey(checkKey);

                    string priceKey = "trialPrice_" + tc.Id;
                    decimal price = 0;
                    if (form.ContainsKey(priceKey))
                        decimal.TryParse(form[priceKey].ToString().Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out price);

                    string noteKey = "trialNote_" + tc.Id;
                    string note = form.ContainsKey(noteKey) ? form[noteKey].ToString() : "";

                    _context.Attendances.Add(new Attendance
                    {
                        LessonId = lessonId,
                        TrialClientId = tc.Id,
                        ResidentId = null,
                        IsPresent = isPresent,
                        PriceAtMoment = price,
                        Note = note
                    });
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Пробный урок проведён. Отмечено @trialClients.Count чел.";
                return RedirectToAction("Index", new { date = DateTime.Today.ToString("yyyy-MM-dd") });
            }

            var existingAttendances = await _context.Attendances
                .Where(a => a.LessonId == lessonId)
                .ToListAsync();

            bool isUpdate = existingAttendances.Any();

            if (isUpdate)
            {
                _context.Attendances.RemoveRange(existingAttendances);
                await _context.SaveChangesAsync();
            }

            var studentIdsList = new List<int>();
            foreach (var key in form.Keys)
            {
                if (key.StartsWith("studentId_"))
                {
                    if (int.TryParse(key.Substring("studentId_".Length), out int sid))
                        studentIdsList.Add(sid);
                }
            }

            foreach (var key in form.Keys)
            {
                if (!key.StartsWith("price_")) continue;

                if (!int.TryParse(key.Substring("price_".Length), out int resId)) continue;

                decimal price = 0;
                decimal.TryParse(form[key].ToString().Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out price);

                bool isPresent = studentIdsList.Contains(resId);

                string noteKey = "note_" + resId;
                string note = form.ContainsKey(noteKey) ? form[noteKey].ToString() : "";

                _context.Attendances.Add(new Attendance
                {
                    LessonId = lessonId,
                    ResidentId = resId,
                    IsPresent = isPresent,
                    PriceAtMoment = price,
                    Note = note
                });

                var student = await _context.Residents.FindAsync(resId);
                if (student != null) student.Balance -= price;

                string feedbackKey = "feedback_" + resId;
                if (form.ContainsKey(feedbackKey))
                {
                    string feedbackText = form[feedbackKey].ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(feedbackText))
                    {
                        var teacherId = HttpContext.Session.GetInt32("TeacherId");
                        string author = "Администратор";
                        if (teacherId != null)
                        {
                            var teacher = await _context.Teachers.FindAsync(teacherId.Value);
                            if (teacher != null) author = teacher.FullName;
                        }
                        _context.ResidentComments.Add(new ResidentComment
                        {
                            ResidentId = resId,
                            Text = feedbackText,
                            Date = DateTime.Now,
                            Author = author
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { date = DateTime.Today.ToString("yyyy-MM-dd") });
        }
    }
}