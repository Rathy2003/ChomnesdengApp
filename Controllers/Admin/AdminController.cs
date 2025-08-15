using BlogApp.DTO;
using BlogApp.helper;
using BlogApp.Models;
using BlogApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers.Admin
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICloudinaryService _cloudinaryService;

        public AdminController(ApplicationDbContext context,ICloudinaryService cloudinaryService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetAllCategory()
        {
            var allCategories = _context.Categories.ToList();
            return Json(new { categories = allCategories });

        }

        public IActionResult Category()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Article()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAllArticle()
        {
            var allArticle = _context.Articles
                .Include(a => a.Category)
                .Select(a => new ArticleDTO
                {
                    Id = a.Id,
                    Title = a.Title,
                    CategoryName = a.Category.Name,
                    Status = a.status,
                    ImageUrl = a.ImageUrl
                })
                .ToList();
            return Json(new { articles = allArticle });

        }

        [HttpGet]
        [Route("Admin/Article/Create")]
        public IActionResult Create() {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        [HttpPost]
        [Route("Admin/Article/CheckTitle")]
        public IActionResult CheckTitle([FromBody] Article article) {
            var exist_article = _context.Articles.FirstOrDefault(a => a.Title.ToLower() == article.Title.ToLower() && a.CategoryId == article.CategoryId);
            if (exist_article == null)
            {
                return Json(new { success = true, message = "ឈ្មោះនេះមិនទាន់មាននោះទេ" });
            }
            else
            {
                return Json(new { success = false, message = "ឈ្មោះនេះមានរួចហើយ" });
            }
        
        }

        [HttpPost]
        [Route("Admin/Article/Create")]
        public IActionResult Create([FromBody] Article article) {

            // check is title exist
            var isExits = _context.Articles.FirstOrDefault(a => a.Title.ToLower() == article.Title.ToLower() && a.CategoryId == article.CategoryId);
            if (isExits != null)
            {
                return Json(new { success = false, message = "ឈ្មោះនេះមានរួចហើយ" });
            }

            article.Slug = SlugHelper.ToSlug(article.Title);

            _context.Articles.Add(article);
            _context.SaveChanges();
            return Json(new {success=true, message="អត្ថបទត្រូវបានបង្កើតដោយជោគជ័យ"});
        }

        [HttpPost("Admin/Article/Delete",Name = "DeleteArticle")]
        public async Task<IActionResult> Delete([FromBody] Article article)
        {
            var exist_article = _context.Articles.FirstOrDefault(a => a.Id == article.Id);
            if(exist_article != null)
            {
                string imageUrl = exist_article.ImageUrl;
                var success = await _cloudinaryService.DeleteImageAsync(imageUrl);
                if (success)
                {
                    _context.Articles.Remove(exist_article);
                    _context.SaveChanges();
                    return Json(new { success = true, message = "អត្ថបទត្រូវបានលុបដោយជោគជ័យ" });
                }
                else
                {
                    return Json(new { success = false });
                }
            }
            return Json(new { id = article.Id });
        }

    }
}
