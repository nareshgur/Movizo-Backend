using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Controllers
{
    [Route("api/Content")]
    [ApiController]
    public class ContentController : ControllerBase
    {
        private readonly IContentRepository _contentRepository;
        private readonly ILogger _logger;
        public ContentController(ILogger logger, IContentRepository contentRepository)
        {
            _logger = logger;
            _contentRepository = contentRepository;
        }
    }
}
