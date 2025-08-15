using BlogApp.DTO;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Components
{
    public class CategoryListingViewComponent:ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public CategoryListingViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(string currentAction, string currentName)
        {
            ViewData["currentAction"] = currentAction;
            ViewData["currentName"] = currentName;
            var categories = await _context.Categories
                          .Include(c => c.Articles)
                          .Select(c => new DisplayCategoryDTO
                          {
                              Id = c.Id,
                              Name = c.Name,
                              ArticleCount = c.Articles.Count
                          }).ToListAsync();
            return View(categories);
        }
    }
}
