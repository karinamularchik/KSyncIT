using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KSyncIT.Data;
using KSyncIT.Models;

namespace KSyncIT.Controllers
{
    public class ResidentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResidentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. СПИСОК ВСЕХ (Index)
        public async Task<IActionResult> Index(string search, string status, string sortOrder)
        {
            // 1. Начинаем запрос
            var query = _context.Residents.Include(r => r.StudyGroup).AsQueryable();

            // 2. Поиск по ФИО или Номеру договора
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.FullName!.Contains(search) || (s.ContractNumber != null && s.ContractNumber.Contains(search)));
            }

            // 3. Фильтрация по статусу (Должники / Активные / Архив / Выпускники)
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "debtors") query = query.Where(s => s.Balance < 0);
                else query = query.Where(s => s.Status == status);
            }

            // 4. Сортировка
            ViewBag.NameSort = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.BalanceSort = sortOrder == "Balance" ? "balance_desc" : "Balance";

            switch (sortOrder)
            {
                case "name_desc": query = query.OrderByDescending(s => s.FullName); break;
                case "Balance": query = query.OrderBy(s => s.Balance); break;
                case "balance_desc": query = query.OrderByDescending(s => s.Balance); break;
                default: query = query.OrderBy(s => s.FullName); break;
            }

            return View(await query.ToListAsync());
        }

        // 2. ОТКРЫТЬ ФОРМУ СОЗДАНИЯ (GET)
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Groups = _context.StudyGroups.ToList();
            return View();
        }

        // 3. СОХРАНИТЬ НОВОГО (POST)
        [HttpPost]
        public async Task<IActionResult> Create(Resident resident, string parentEmail, string password)
        {
            // 1. Сохраняем ребенка в базу
            _context.Residents.Add(resident);
            await _context.SaveChangesAsync();

            // 2. Если менеджер ввел email, создаем аккаунт для родителя
            if (!string.IsNullOrEmpty(parentEmail))
            {
                var newUser = new User
                {
                    Email = parentEmail,
                    Password = string.IsNullOrEmpty(password) ? "123" : password, // Если пароль не ввели, будет 120
                    Role = "Parent",
                    ResidentId = resident.Id // Привязываем аккаунт к этому ребенку
                };
                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        // 4. КАРТОЧКА КЛИЕНТА (Details)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            // ВАЖНО: Добавляем .Include(r => r.ProjectFiles), чтобы они загрузились из базы!
            var resident = await _context.Residents
                .Include(r => r.Transactions)
                .Include(r => r.Attendances)
                .Include(r => r.ResidentComments)
                .Include(r => r.ProjectFiles) // ВОТ ЭТА СТРОЧКА — СПАСЕНИЕ
                .Include(r => r.StudyGroup)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (resident == null) return NotFound();

            ViewBag.ActualLessons = await _context.Lessons
                .Where(l => l.StudyGroupId == resident.StudyGroupId || l.ResidentId == resident.Id)
                .OrderBy(l => l.StartTime)
                .ToListAsync();

            return View(resident);
        }

        // 5. ОТКРЫТЬ ФОРМУ ПРАВКИ (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var resident = await _context.Residents.FindAsync(id);
            if (resident == null) return NotFound();

            ViewBag.Groups = _context.StudyGroups.ToList();
            return View(resident);
        }

        // 6. СОХРАНИТЬ ПРАВКУ (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Resident resident)
        {
            if (id != resident.Id) return NotFound();

            _context.Update(resident);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = resident.Id });
        }

        // 7. ПЕЧАТЬ ДОГОВОРА
        public async Task<IActionResult> PrintContract(int id)
        {
            var resident = await _context.Residents
                .Include(r => r.StudyGroup).ThenInclude(g => g.Course)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (resident == null) return NotFound();
            return View(resident);
        }

        // 8. В АРХИВ
        [HttpPost]
        public async Task<IActionResult> Archive(int id)
        {
            var res = await _context.Residents.FindAsync(id);
            if (res != null) { res.Status = "Архив"; await _context.SaveChangesAsync(); }
            return RedirectToAction("Details", new { id = id });
        }

        // 9. ВОССТАНОВИТЬ
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var res = await _context.Residents.FindAsync(id);
            if (res != null) { res.Status = "Активен"; await _context.SaveChangesAsync(); }
            return RedirectToAction("Details", new { id = id });
        }

        // 10. ДОБАВИТЬ КОММЕНТАРИЙ
        [HttpPost]
        public async Task<IActionResult> AddComment(int residentId, string text)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                var authorName = await GetAuthorNameAsync();

                _context.ResidentComments.Add(new ResidentComment
                {
                    ResidentId = residentId,
                    Text = text,
                    Date = DateTime.Now,
                    Author = authorName
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Details", new { id = residentId });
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
        public async Task<IActionResult> Graduate(int id)
        {
            var resident = await _context.Residents.FindAsync(id);
            if (resident != null)
            {
                resident.Status = "Выпускник";
                resident.StudyGroupId = null; // Убираем из группы, чтобы освободить место для новых
                await _context.SaveChangesAsync();
            }
            // Возвращаемся в ту же карточку, чтобы увидеть изменения
            return RedirectToAction("Details", new { id = id });
        }
        public async Task<IActionResult> MyCabinet()
        {
            // Берем ID ребенка из сессии (кто залогинился)
            var resId = HttpContext.Session.GetInt32("ResidentId");
            if (resId == null) return RedirectToAction("LoginChoice", "Home");

            var student = await _context.Residents
                .Include(r => r.StudyGroup).ThenInclude(g => g.Teacher)
                .Include(r => r.ProjectFiles)
                .Include(r => r.Transactions)
                .Include(r => r.Attendances)
                .Include(r => r.ResidentComments)
                .FirstOrDefaultAsync(r => r.Id == resId);

            if (student == null) return NotFound();

            // Расписание для ребенка (только группы >= 3 человек)
            var allLessons = await _context.Lessons
                .Include(l => l.StudyGroup).ThenInclude(g => g.Residents)
                .Where(l => l.StudyGroupId == student.StudyGroupId || l.ResidentId == student.Id)
                .OrderBy(l => l.StartTime)
                .ToListAsync();

            ViewBag.MyLessons = allLessons.Where(l =>
                l.ResidentId != null ||
                (l.StudyGroup != null && l.StudyGroup.Residents.Count >= 3)
            ).ToList();

            // Общий каталог курсов
            ViewBag.AllGroups = await _context.StudyGroups.Include(g => g.Course).Include(g => g.Residents).ToListAsync();

            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> AddIncome(int residentId, string amount, string method, string location, string comment, string payer, DateTime date)
        {
            var resident = await _context.Residents.FindAsync(residentId);
            if (resident == null) return NotFound();

            // Чистим строку суммы и превращаем в число
            string cleanAmount = amount.Replace(".", ",");
            if (!decimal.TryParse(cleanAmount, out decimal parsedAmount))
            {
                // Если через запятую не вышло, пробуем через точку
                decimal.TryParse(amount.Replace(",", "."), out parsedAmount);
            }

            var transaction = new Transaction
            {
                ResidentId = residentId,
                Amount = parsedAmount,
                Type = "Income",
                PaymentMethod = method,
                Location = location,
                Description = comment,
                PayerName = payer,
                Date = date
            };

            resident.Balance += parsedAmount; // Прибавляем к балансу
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = residentId });
        }

        [HttpPost]
        public async Task<IActionResult> EditIncome(int transactionId, string newAmount, DateTime date, string method, string comment)
        {
            var transaction = await _context.Transactions.FindAsync(transactionId);
            if (transaction == null) return NotFound();

            var resident = await _context.Residents.FindAsync(transaction.ResidentId);
            if (resident == null) return NotFound();

            // Откатываем старую сумму
            resident.Balance -= transaction.Amount;

            // Обновляем транзакцию
            string cleanAmount = newAmount.Replace(".", ",");
            if (!decimal.TryParse(cleanAmount, out decimal parsedAmount))
                decimal.TryParse(newAmount.Replace(",", "."), out parsedAmount);

            transaction.Amount = parsedAmount;
            transaction.Date = date;
            transaction.PaymentMethod = method;
            transaction.Description = comment;

            // Прибавляем новую сумму
            resident.Balance += parsedAmount;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = transaction.ResidentId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteIncome(int transactionId)
        {
            var transaction = await _context.Transactions.FindAsync(transactionId);
            if (transaction == null) return NotFound();

            var resident = await _context.Residents.FindAsync(transaction.ResidentId);
            if (resident != null)
                resident.Balance -= transaction.Amount;

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = transaction.ResidentId });
        }
        [HttpPost]
        public async Task<IActionResult> UploadProject(int residentId, IFormFile projectFile)
        {
            if (projectFile != null && projectFile.Length > 0)
            {
                // Создаем папку, если её вдруг нет
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "projects");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(projectFile.FileName);
                var fullPath = Path.Combine(path, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await projectFile.CopyToAsync(stream);
                }

                // Сохраняем в БД
                _context.ProjectFiles.Add(new ProjectFile
                {
                    ResidentId = residentId,
                    FileName = projectFile.FileName,
                    FilePath = "/uploads/projects/" + fileName,
                    FileType = Path.GetExtension(projectFile.FileName),
                    UploadDate = DateTime.Now
                });

                await _context.SaveChangesAsync(); // Проверь, чтобы это было!
            }
            return RedirectToAction("Details", new { id = residentId });
        }
    }
}