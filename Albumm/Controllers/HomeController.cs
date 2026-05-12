using Albumm.Models;
using Microsoft.AspNetCore.Mvc;

namespace Albumm.Controllers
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