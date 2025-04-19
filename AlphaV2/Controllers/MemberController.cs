using Microsoft.AspNetCore.Mvc;
using Domain.Models;

namespace AlphaV2.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
