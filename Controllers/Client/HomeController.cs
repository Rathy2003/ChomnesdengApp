using BlogApp.DTO;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BlogApp.Controllers.Client
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("/")]
        [HttpGet("/articles")]
        public IActionResult Index([FromQuery] string? q)
        {
            return View();
        }

        [HttpGet("/categories/{name}")]
        public IActionResult Category(string name)
        {
            ViewData["category"] = name;
            return View("~/Views/Home/Index.cshtml");
        }
    }
}
