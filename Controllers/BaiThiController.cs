using Microsoft.AspNetCore.Mvc;
using TranVanTung_231230954.Models;

namespace TranVanTung_231230954.Controllers
{
    public class BaiThiController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
