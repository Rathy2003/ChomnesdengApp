using BlogApp.helper;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BlogApp.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        [DataType(DataType.Text)]
        public string Content { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public bool status { get; set; }

        public Category Category { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
