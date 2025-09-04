using Microsoft.AspNetCore.Mvc;
using WEBAPI_DEMO.MyLogging;

namespace WEBAPI_DEMO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : Controller
    {
        //tightly coupled structure.
        private readonly IMyLogger _logger;
        public DemoController()
        {
            _logger = new LogToFile();
        }

        [HttpGet(Name ="LogToFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult Index()
        {
            _logger.Log("Index method Logged.");
            return Ok(new { Message = "Successfully Logged." });
        }
    }
}
