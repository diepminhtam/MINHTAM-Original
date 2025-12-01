using Microsoft.AspNetCore.Mvc;

namespace MINHTAM_Original.Controllers
{
    public class PolicyController : Controller
    {
        public IActionResult Shipping() => View();
        public IActionResult Return() => View();
        public IActionResult Privacy() => View();
        public IActionResult Terms() => View();
        public IActionResult Support() => View();
    }
}
