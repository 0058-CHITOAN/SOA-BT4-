
using Microsoft.AspNetCore.Mvc;

namespace HelloWord.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {

        [HttpGet]
        public IActionResult GetHello()
        {
            return Ok(new { message = "Hello World" });
        }

    }
}
