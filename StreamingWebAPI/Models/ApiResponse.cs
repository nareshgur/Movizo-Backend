using System.Net;

namespace StreamingWebAPI.Models
{
    public class ApiResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public List<string> ErrorMessages { get; set; } = new List<string>();
        public bool IsSuccess { get; set; } = true;
        public Object Result { get; set; }
    }
}
