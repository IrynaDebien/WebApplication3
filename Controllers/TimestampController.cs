using Microsoft.AspNetCore.Mvc;
using WebApplication3.Services.Timestamp;

namespace WebApplication3.Controllers
{
    public class TimestampController : Controller
    {
        private readonly ITimestampService _timestampService;
        public TimestampController(ITimestampService timestampService)
        {
            _timestampService = timestampService;
        }
        public IActionResult Index()
        {
            ViewData["Seconds"] = _timestampService.TimestampSeconds();
            ViewData["Milliseconds"] = _timestampService.TimestampMilliseconds();
            ViewData["EpochTime"] = _timestampService.EpochTime().ToString("yyyy-MM-dd HH:mm:ss");
            return View();
        }

    }
}
