using BlogApp.DTO;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Components
{
    public class CategoriesViewComponent:ViewComponent
    {
        private readonly ApplicationDbContext _context;
        public CategoriesViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _context.Categories.Select(c => new DisplayCategoryDTO
            {
                Id = c.Id,
                Name = c.Name,

            }).ToListAsync();
            return View(categories);
        }
    }
}
