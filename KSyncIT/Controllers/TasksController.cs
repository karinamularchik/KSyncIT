using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KSyncIT.Data;
using KSyncIT.Models;

namespace KSyncIT.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Вывод списка задач (наша будущая Канбан-доска)
        public async Task<IActionResult> Index()
        {
            return View(await _context.StaffTasks.ToListAsync());
        }

        // Страница создания задачи
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(StaffTask staffTask)
        {
            _context.Add(staffTask);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // 1. Открыть страницу редактирования
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var task = await _context.StaffTasks.FindAsync(id);
            if (task == null) return NotFound();
            return View(task);
        }

        // 2. Сохранить изменения
        [HttpPost]
        public async Task<IActionResult> Edit(int id, StaffTask staffTask)
        {
            if (id != staffTask.Id) return NotFound();

            _context.Update(staffTask);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 3. Удаление задачи
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.StaffTasks.FindAsync(id);
            if (task != null)
            {
                _context.StaffTasks.Remove(task);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }

}