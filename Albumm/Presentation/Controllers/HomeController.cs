using Microsoft.AspNetCore.Mvc;

namespace Albumm.Presentation.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HomeController : ControllerBase 
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok(new { message = "Welcome to Albumm API" }); 
        }
    }
} 