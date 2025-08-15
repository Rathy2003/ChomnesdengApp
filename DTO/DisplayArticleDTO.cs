using BlogApp.helper;
using System.Net;
using System.Text.RegularExpressions;

namespace BlogApp.DTO
{
    public class DisplayArticleDTO
    {

        private readonly int maxLength = 150;

        public int Id { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Image { get; set; }
        public string CategoryName { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FormatCreatedAt => Utils.ToKhmerDate(CreatedAt);
        public string Description => StripHtml(Content);

        private string StripHtml(string input) {
            string noImage = Regex.Replace(input, "<img[^>]*>", string.Empty, RegexOptions.IgnoreCase);
            string html = WebUtility.HtmlDecode(Regex.Replace(noImage, "<.*?>", string.Empty));
            if (html.Length > maxLength)
                return html.Substring(0, maxLength) + "...";
            return html;
        } 
    }
}
