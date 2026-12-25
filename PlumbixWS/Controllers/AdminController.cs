using Microsoft.AspNetCore.Mvc;

namespace PlumbixWS.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
