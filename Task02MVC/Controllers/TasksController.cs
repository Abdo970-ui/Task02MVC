using Microsoft.AspNetCore.Mvc;
using ToDoListApp.Data;
using ToDoListApp.Models;

namespace ToDoListApp.Controllers
{
    public class TasksController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();

        public IActionResult Index(int page = 1, int pageSize = 5)
        {
            var query = _context.TodoTasks
                                .OrderBy(t => t.Id)
                                .AsQueryable();

            var totalItems = query.Count();

            var tasks = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TodoTask task, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var uploadsPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot", "uploads"
                );

                Directory.CreateDirectory(uploadsPath);

                var fileName = Guid.NewGuid() + "_" + file.FileName;
                var filePath = Path.Combine(uploadsPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                file.CopyTo(stream);

                task.FileName = fileName;
            }

            _context.TodoTasks.Add(task);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var task = _context.TodoTasks.Find(id);
            if (task == null)
                return NotFound();

            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(TodoTask task, IFormFile file)
        {
            var existingTask = _context.TodoTasks.Find(task.Id);
            if (existingTask == null)
                return NotFound();

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.Deadline = task.Deadline;
            existingTask.IsCompleted = task.IsCompleted;

            if (file != null && file.Length > 0)
            {
                if (!string.IsNullOrEmpty(existingTask.FileName))
                {
                    var oldPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot", "uploads", existingTask.FileName
                    );

                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var uploadsPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot", "uploads"
                );

                Directory.CreateDirectory(uploadsPath);

                var fileName = Guid.NewGuid() + "_" + file.FileName;
                var filePath = Path.Combine(uploadsPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                file.CopyTo(stream);

                existingTask.FileName = fileName;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var task = _context.TodoTasks.Find(id);

            if (task != null)
            {
                if (!string.IsNullOrEmpty(task.FileName))
                {
                    var filePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot", "uploads", task.FileName
                    );

                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }

                _context.TodoTasks.Remove(task);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public IActionResult Download(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return NotFound();

            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot", "uploads", fileName
            );

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            return PhysicalFile(filePath, "application/octet-stream", fileName);
        }
    }
}