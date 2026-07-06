using Microsoft.AspNetCore.Mvc;
using KSyncIT.Data;
using KSyncIT.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace KSyncIT.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AccountController(ApplicationDbContext context) { _context = context; }

        [HttpGet]
        public IActionResult Login(string role)
        {
            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendCode(string email, string role)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Role == role);
            if (user == null)
            {
                ViewBag.Error = "Пользователь не найден";
                ViewBag.Role = role;
                return View("Login");
            }

            string code = new Random().Next(100000, 999999).ToString();
            user.TempCode = code;
            await _context.SaveChangesAsync();

            TempData["SystemNotification"] = code;
            return RedirectToAction("Verify", new { email = email });
        }

        [HttpGet]
        public IActionResult Verify(string email)
        {
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        public IActionResult Verify(string email, string code, string password)
        {
            // Ищем пользователя в базе
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                // 1. Запоминаем роль
                HttpContext.Session.SetString("UserRole", user.Role ?? "Guest");

                // 2. Если это Педагог — запоминаем ЕГО ID
                if (user.TeacherId != null)
                    HttpContext.Session.SetInt32("TeacherId", user.TeacherId.Value);

                // 3. Если это Родитель — запоминаем ID КОНКРЕТНО ЕГО РЕБЕНКА
                if (user.ResidentId != null)
                    HttpContext.Session.SetInt32("ResidentId", user.ResidentId.Value);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Неверные данные";
            return View();
        }
        // Метод для быстрого переключения ролей без логина (для курсовой)
        public IActionResult SwitchRole(string role)
        {
            // 1. Очищаем старые данные
            HttpContext.Session.Clear();

            // 2. Ставим новую роль в сессию
            HttpContext.Session.SetString("UserRole", role);
            if (role == "Teacher")
            {
                var firstTeacher = _context.Teachers.FirstOrDefault();
                if (firstTeacher != null) HttpContext.Session.SetInt32("TeacherId", firstTeacher.Id);
            }
            else if (role == "Parent")
            {
                var firstStudent = _context.Residents.FirstOrDefault();
                if (firstStudent != null) HttpContext.Session.SetInt32("ResidentId", firstStudent.Id);
            }

            // 4. Перекидываем на главную, она сама решит куда нас направить
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Очищаем всё: роль, ID учителя, ID студента
            return RedirectToAction("LoginChoice", "Home"); 
        }
    }
}