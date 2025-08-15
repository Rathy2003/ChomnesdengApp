using BlogApp.DTO;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers.Admin
{
    public class ArticleController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ArticleController(ApplicationDbContext context)
        {
            _context = context;
        }

        

        [HttpPost("Admin/Category/Create",Name = "CreateCategory")]
        public IActionResult Create([FromBody] Category category)
        {
            category.Name = category.Name.Trim();
            if (category.Description?.Trim().Length > 0)
            {
                category.Description = category.Description.Trim();
            }
            else
            {
                category.Description = null;
            }
            var isExits = _context.Categories.FirstOrDefault(c => c.Name.ToLower() == category.Name.ToLower());
            if (isExits == null)
            {
                var newCategory = _context.Categories.Add(category);
                _context.SaveChanges();
                return Json(new { success = true, id = newCategory.Entity.Id, message = "Category created successfully" });
            }
            else
            {
                return Json(new { success = false, message = "ឈ្មោះនេះមានរួចហើយ" });
            }

        }

        [HttpPost("Admin/Category/Update", Name = "UpdateCategory")]
        public IActionResult Update([FromBody] Category category)
        {
            // check if name exist
            var exist_category = _context.Categories.FirstOrDefault(c => c.Name.ToLower() == category.Name.ToLower() && c.Id != category.Id);
            if (exist_category == null)
            {
                exist_category = _context.Categories.FirstOrDefault(c => c.Id == category.Id);
                if (exist_category != null)
                {
                    exist_category.Name = category.Name.Trim();
                    exist_category.Description = category.Description;
                    _context.Categories.Update(exist_category);
                    _context.SaveChanges();
                    return Json(new { success = true, message = "Category updated successfully" });
                }

                return Json(new { success = false, message = "រកមិនឃើញប្រភេទអត្ថបទនេះនោះទេ" });
            }
            else
            {
                return Json(new { success = false, message = "ឈ្មោះនេះមានរួចហើយ" });
            }

        }

        [HttpPost]
        public IActionResult Delete([FromBody] Category cate)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == cate.Id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
                return Json(new { success = true, message = "ប្រភេទអត្ថបទត្រូវបានលុបដោយជោគជ័យ" });
            }
            return Json(new { success = false,id=cate.Id, message = "រកមិនឃើញប្រភេទអត្ថបទនេះនោះទេ" });
        }
    }
}
