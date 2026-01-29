using Microsoft.AspNetCore.Mvc;

namespace SignalRTest.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class SignalRTestController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "SignalR Test Controller is working!";
        }
    }
}
