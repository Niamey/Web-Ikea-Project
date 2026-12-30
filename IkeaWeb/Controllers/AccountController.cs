using Microsoft.AspNetCore.Mvc;

namespace IkeaWeb.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
