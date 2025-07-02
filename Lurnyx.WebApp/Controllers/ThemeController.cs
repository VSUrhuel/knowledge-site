using Microsoft.AspNetCore.Mvc;

namespace Lurnyx.WebApp.Controllers
{
    public class ThemeController : Controller
    {

        [HttpPost]
        public IActionResult Set([FromBody] ThemeModel model)
        {
            ViewBag.LoginView = false; // or true if this is a login view
            Response.Cookies.Append("Theme", model.IsDark ? "Dark" : "Light",
                new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1) });
            return Ok();
        }

        [HttpPost]
        public IActionResult SetTheme([FromBody] ThemeModel model)
        {
            Response.Cookies.Append("Theme", model.IsDark ? "Dark" : "Light",
                new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1) });
            return Ok();
        }

    }

    public class ThemeModel
    {
        public bool IsDark { get; set; }
    }
}
