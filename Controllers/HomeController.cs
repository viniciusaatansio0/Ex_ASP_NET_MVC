
using Microsoft.AspNetCore.Mvc;


namespace Ex_ASP_NET_MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}