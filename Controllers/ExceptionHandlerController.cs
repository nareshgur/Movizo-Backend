using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StreamingWebAPI.Controllers
{
    [ApiController]
    [Route("/api/Exception")]
    [AllowAnonymous]
    [ApiExplorerSettings(IgnoreApi =true)]
    public class ExceptionHandlerController : ControllerBase
    {
        [HttpGet("handler")]
        public IActionResult ErrorHandler() => Problem();
    }
}
