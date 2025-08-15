using System.ComponentModel.DataAnnotations;

namespace BlogApp.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "សួមបញ្ចូលអាសយដ្ឋានអ៊ីម៉ែល")]
        [EmailAddress(ErrorMessage = "សួមបញ្ចូលអាសយដ្ឋានអ៊ីម៉ែល")]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "សួមបញ្ចូលពាក្យសម្ងាត់")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
