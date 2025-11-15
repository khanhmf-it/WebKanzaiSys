using Microsoft.AspNetCore.Mvc;

namespace WebKanzaiSys.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
