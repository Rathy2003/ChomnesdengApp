using BlogApp.helper;

namespace BlogApp.DTO
{
    public class ViewArticleDTO
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Slug { get; set; }
        public string CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedAtDisplay => Utils.ToKhmerDate(CreatedAt);
    }
}
