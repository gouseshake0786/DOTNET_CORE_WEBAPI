using Microsoft.AspNetCore.Mvc;
using WEBAPI_DEMO.MyLogging;

namespace WEBAPI_DEMO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoDependencyController : Controller
    {
        //loosely coupled structure using Dependency Injection.
        private readonly IMyLogger _myLogger;

        public DemoDependencyController(IMyLogger myLogger)
        {
            _myLogger = myLogger;
        }

        [HttpGet(Name = "LogInformation")]
        public ActionResult LogInformation()
        {
            _myLogger.Log("Looged Succesfully using Dependency Injection.");
            return Ok(new { Message = "Successfully Logged using Dependency Injection." });
        }
    }
}
