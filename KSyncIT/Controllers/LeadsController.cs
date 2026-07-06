using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KSyncIT.Data;
using KSyncIT.Models;

namespace KSyncIT.Controllers
{
    public class LeadsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeadsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string status, string search)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var teacherId = HttpContext.Session.GetInt32("TeacherId");
            if (role != "Manager" && role != "Teacher") return RedirectToAction("LoginChoice", "Home");

            var query = _context.TrialClients
                .Include(t => t.Lesson).ThenInclude(l => l.StudyGroup)
                .Include(t => t.Resident)
                .AsQueryable();

            // Педагог видит только лиды со своих уроков
            if (role == "Teacher" && teacherId != null)
            {
                query = query.Where(t => t.Lesson!.TeacherId == teacherId.Value);
            }

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);
            else
                query = query.Where(t => t.Status != "Converted");

            if (!string.IsNullOrEmpty(search))
                query = query.Where(t =>
                    t.ChildFullName!.Contains(search) ||
                    t.ParentName!.Contains(search) ||
                    t.ParentPhone!.Contains(search));

            var leads = await query.OrderByDescending(t => t.Lesson!.StartTime).ToListAsync();

            ViewBag.SelectedStatus = status ?? "";
            ViewBag.Search = search ?? "";
            ViewBag.NewCount = await _context.TrialClients.CountAsync(t => t.Status == "New" || t.Status == "");
            ViewBag.IgnoredCount = await _context.TrialClients.CountAsync(t => t.Status == "Ignored");
            ViewBag.ConvertedCount = await _context.TrialClients.CountAsync(t => t.Status == "Converted");

            return View(leads);
        }

        public async Task<IActionResult> Details(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager" && role != "Teacher") return RedirectToAction("LoginChoice", "Home");

            var lead = await _context.TrialClients
                .Include(t => t.Lesson).ThenInclude(l => l.StudyGroup)
                .Include(t => t.Resident)
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (lead == null) return NotFound();

            ViewBag.Groups = await _context.StudyGroups.OrderBy(g => g.Name).ToListAsync();
            ViewBag.Comments = lead.Comments.OrderByDescending(c => c.Date).ToList();

            return View(lead);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(int trialClientId, string text)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager" && role != "Teacher") return RedirectToAction("LoginChoice", "Home");

            if (!string.IsNullOrWhiteSpace(text))
            {
                var authorName = await GetAuthorNameAsync();

                _context.ResidentComments.Add(new ResidentComment
                {
                    TrialClientId = trialClientId,
                    Text = text,
                    Date = DateTime.Now,
                    Author = authorName
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = trialClientId });
        }

        private async Task<string> GetAuthorNameAsync()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Teacher")
            {
                var teacherId = HttpContext.Session.GetInt32("TeacherId");
                if (teacherId != null)
                {
                    var teacher = await _context.Teachers.FindAsync(teacherId.Value);
                    if (teacher != null) return teacher.FullName ?? "Преподаватель";
                }
                return "Преподаватель";
            }
            else if (role == "Manager")
            {
                var teacherId = HttpContext.Session.GetInt32("TeacherId");
                if (teacherId != null)
                {
                    var teacher = await _context.Teachers.FindAsync(teacherId.Value);
                    if (teacher != null) return teacher.FullName ?? "Менеджер";
                }
                return "Администратор";
            }
            return "Пользователь";
        }

        [HttpPost]
        public async Task<IActionResult> Ignore(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            var lead = await _context.TrialClients.FindAsync(id);
            if (lead == null) return NotFound();

            lead.Status = "Ignored";
            await _context.SaveChangesAsync();
            TempData["Success"] = "Лид отмечен как «Проигнорирован».";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            var lead = await _context.TrialClients.FindAsync(id);
            if (lead == null) return NotFound();

            lead.Status = "New";
            await _context.SaveChangesAsync();
            TempData["Success"] = "Лид восстановлен в «Новый».";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> ConvertToResident(int id, string fullName, string phone, string parentName,
            int? studyGroupId, string? address, string? gender, DateTime? birthDate)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            var lead = await _context.TrialClients.FindAsync(id);
            if (lead == null) return NotFound();

            var resident = new Resident
            {
                FullName = fullName,
                Phone = phone,
                ParentName = parentName,
                StudyGroupId = studyGroupId,
                Address = address,
                Gender = gender,
                BirthDate = birthDate,
                Age = birthDate.HasValue ? (int)((DateTime.Now - birthDate.Value).TotalDays / 365.25) : 0,
                Status = "Активен",
                StartDate = DateTime.Now,
                Balance = 0
            };

            _context.Residents.Add(resident);
            await _context.SaveChangesAsync();

            lead.Status = "Converted";
            lead.ResidentId = resident.Id;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Клиент «{resident.FullName}» успешно создан!";
            return RedirectToAction("Details", "Residents", new { id = resident.Id });
        }
    }
}
