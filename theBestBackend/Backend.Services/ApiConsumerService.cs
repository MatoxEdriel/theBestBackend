using Microsoft.AspNetCore.Mvc;

namespace theBestBackend.Backend.Services
{
    public class ApiConsumerService : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
