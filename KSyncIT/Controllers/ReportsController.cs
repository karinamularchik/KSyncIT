using ClosedXML.Excel;
using KSyncIT.Data;
using KSyncIT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KSyncIT.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ReportsController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Manager") return RedirectToAction("LoginChoice", "Home");

            var allStudents = await _context.Residents.ToListAsync();
            var allGroups = await _context.StudyGroups.Include(g => g.Residents).Include(g => g.Course).ToListAsync();
            var allTeachers = await _context.Teachers.ToListAsync();
            var allLessons = await _context.Lessons.Include(l => l.StudyGroup).ToListAsync();
            var allAttendances = await _context.Attendances.ToListAsync();
            var allTransactions = await _context.Transactions.ToListAsync();

            // Общая статистика
            ViewBag.TotalStudents = allStudents.Count;
            ViewBag.ActiveStudents = allStudents.Count(s => s.Status == "Активен");
            ViewBag.TotalGroups = allGroups.Count;
            ViewBag.TotalTeachers = allTeachers.Count;
            ViewBag.TotalLessons = allLessons.Count;

            // Балансы
            ViewBag.TotalBalance = allStudents.Sum(s => s.Balance);
            ViewBag.AverageBalance = allStudents.Any() ? allStudents.Average(s => s.Balance) : 0;

            // Должники (баланс < 0)
            var debtors = allStudents.Where(s => s.Balance < 0).OrderBy(s => s.Balance).ToList();
            ViewBag.Debtors = debtors;
            ViewBag.DebtorsTotal = debtors.Sum(s => Math.Abs(s.Balance));

            // Группы с низкой наполняемостью (менее 3 человек)
            var lowGroups = allGroups.Where(g => g.Residents.Count < 3).ToList();
            ViewBag.LowGroups = lowGroups;

            // Выпускники
            ViewBag.Graduates = allStudents.Where(s => s.Status == "Выпускник").ToList();

            // Наполняемость групп для диаграммы
            var groupStats = allGroups.Select(g => new { g.Name, Count = g.Residents.Count, g.MaxCapacity }).ToList();
            ViewBag.GroupStats = groupStats;

            // Доходы по месяцам (текущий год)
            var monthlyIncome = allTransactions
                .Where(t => t.Type == "Income" && t.Date.Year == DateTime.Now.Year)
                .GroupBy(t => t.Date.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(t => t.Amount) })
                .OrderBy(x => x.Month)
                .ToList();
            ViewBag.MonthlyIncome = monthlyIncome;

            return View();
        }

        [HttpPost]
        public IActionResult ExportDebtors()
        {
            var debtors = _context.Residents.Where(r => r.Balance < 0).OrderBy(r => r.Balance).ToList();

            using (var workbook = new XLWorkbook())
            {
                // --- Лист 1: Таблица должников ---
                var ws = workbook.Worksheets.Add("Должники");

                // Заголовок
                ws.Cell(1, 1).Value = "ОТЧЁТ ПО ЗАДОЛЖЕННОСТЯМ";
                ws.Range(1, 1, 1, 4).Merge();
                ws.Range(1, 1, 1, 4).Style.Font.Bold = true;
                ws.Range(1, 1, 1, 4).Style.Font.FontSize = 14;
                ws.Range(1, 1, 1, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                ws.Cell(2, 1).Value = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";
                ws.Range(2, 1, 2, 4).Merge();
                ws.Range(2, 1, 2, 4).Style.Font.FontColor = XLColor.Gray;
                ws.Range(2, 1, 2, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Шапка таблицы
                ws.Cell(4, 1).Value = "№";
                ws.Cell(4, 2).Value = "ФИО ученика";
                ws.Cell(4, 3).Value = "Группа";
                ws.Cell(4, 4).Value = "Сумма долга (₽)";

                var headerRange = ws.Range(4, 1, 4, 4);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#DC3545");
                headerRange.Style.Font.FontColor = XLColor.White;
                headerRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                // Данные
                for (int i = 0; i < debtors.Count; i++)
                {
                    ws.Cell(i + 5, 1).Value = i + 1;
                    ws.Cell(i + 5, 2).Value = debtors[i].FullName;
                    ws.Cell(i + 5, 3).Value = _context.StudyGroups
                        .Where(g => g.Id == debtors[i].StudyGroupId)
                        .Select(g => g.Name).FirstOrDefault() ?? "—";
                    ws.Cell(i + 5, 4).Value = Math.Abs(debtors[i].Balance);
                    ws.Cell(i + 5, 4).Style.NumberFormat.Format = "#,##0.00";

                    // Чередование строк
                    if (i % 2 == 0)
                    {
                        ws.Range(i + 5, 1, i + 5, 4).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF5F5");
                    }
                }

                // Итого
                int totalRow = debtors.Count + 5;
                ws.Cell(totalRow, 3).Value = "ИТОГО:";
                ws.Cell(totalRow, 3).Style.Font.Bold = true;
                ws.Cell(totalRow, 4).Value = debtors.Sum(d => Math.Abs(d.Balance));
                ws.Cell(totalRow, 4).Style.Font.Bold = true;
                ws.Cell(totalRow, 4).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(totalRow, 4).Style.Fill.BackgroundColor = XLColor.FromHtml("#DC3545");
                ws.Cell(totalRow, 4).Style.Font.FontColor = XLColor.White;

                // Ширина колонок
                ws.Column(1).Width = 6;
                ws.Column(2).Width = 35;
                ws.Column(3).Width = 20;
                ws.Column(4).Width = 18;

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"Должники_{DateTime.Now:dd.MM.yyyy}.xlsx");
                }
            }
        }
    }
}
