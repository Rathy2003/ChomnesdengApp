using BlogApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.Controllers
{
    [Authorize]
    public class AuthController : Controller
    {
        [Route("/login")]
        public IActionResult Index()
        {
            return Content(User.Identity.Name);
        }

    }
}