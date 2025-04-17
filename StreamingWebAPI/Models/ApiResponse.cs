using System.Net;

namespace StreamingWebAPI.Models
{
    public class ApiResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public List<string> ErrorMessages { get; set; }
        public bool IsSuccess { get; set; } = true;
        public Object Result { get; set; }
    }
}
