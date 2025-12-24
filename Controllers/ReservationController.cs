using Microsoft.AspNetCore.Mvc;

namespace SmartParkPro.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Index()
        {
            return View();

        }
    }
}
