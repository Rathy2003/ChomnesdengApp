namespace BlogApp.DTO
{
    public class ArticleDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string CategoryName { get; set; }
        public bool Status { get; set; }
        public string ImageUrl { get; set; }
    }
}
