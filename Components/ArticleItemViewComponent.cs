using BlogApp.DTO;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Components
{
    public class ArticleItemViewComponent: ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public ArticleItemViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(String? category,String? q)
        {
            var query = _context.Articles.AsNoTracking();
            if(category != null)
            {
                query = query.Where(a => a.Category.Name == category);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(q))
                {
                    query = query.Where(a => EF.Functions.ILike(a.Title, $"%{q}%"));
                }
            }
            var article = await query.Include(a => a.Category).Select(a => new DisplayArticleDTO
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                CategoryName = a.Category.Name,
                Image = a.ImageUrl,
                CreatedAt = a.CreatedAt,
                Content = a.Content
            }).ToListAsync();
            return View(article);
        }
    }
}
