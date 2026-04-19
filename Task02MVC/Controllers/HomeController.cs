using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Task02MVC.Models;
using ToDoListApp.Data;

namespace Task02MVC.Controllers
{
    public class HomeController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            
            ViewBag.TotalTasks = _context.TodoTasks.Count();
            ViewBag.CompletedTasks = _context.TodoTasks.Count(t => t.IsCompleted);
            ViewBag.PendingTasks = _context.TodoTasks.Count(t => !t.IsCompleted);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
