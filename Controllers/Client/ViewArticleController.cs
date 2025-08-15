using BlogApp.DTO;
using BlogApp.helper;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers.Client
{
    public class ViewArticleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ViewArticleController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("/articles/{slug}")]
        public IActionResult Index(string slug)
        {
            var article = _context.Articles.Include(a => a.Category)
                .Where(a => a.Slug == slug)
                .Select(a => new ViewArticleDTO
                {
                    Title = a.Title,
                    Slug = a.Slug,
                    CategoryName = a.Category.Name,
                    CreatedAt = a.CreatedAt,
                    Content = a.Content
                }).ToList()
                .FirstOrDefault();

            var related_artcle = _context.Articles.Include(a => a.Category)
                    .Select(a => new DisplayArticleDTO
                    {
                        Id = a.Id,
                        Title = a.Title,
                        Slug = a.Slug,
                        CategoryName = a.Category.Name,
                        Image = a.ImageUrl,
                        CreatedAt = a.CreatedAt
                    }).ToList();

            var model = new ViewArticleRelatedArticleViewModel
            {
                Article = article,
                RelatedArticles = related_artcle
            };
        
                
            return View("~/Views/Client/ViewArticle.cshtml",model);
        }
    }
}
