using BlogApp.DTO;

namespace BlogApp.Models
{
    public class ViewArticleRelatedArticleViewModel
    {
        public ViewArticleDTO Article { get; set; }
        public List<DisplayArticleDTO> RelatedArticles { get; set; }
    }
}
