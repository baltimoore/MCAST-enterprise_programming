using Microsoft.AspNetCore.Mvc;

namespace Frontend.Controllers
{
    public class ErrorController : Controller
    {
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index(int statusCode = 500)
        {
            Response.StatusCode = statusCode;
            return View(statusCode);
        }
    }
}
