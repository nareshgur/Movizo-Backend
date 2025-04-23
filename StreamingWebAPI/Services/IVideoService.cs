using StreamingWebAPI.Models;

namespace StreamingWebAPI.Services
{
    public interface IVideoService
    {
        Task<(Stream? Stream, string? MimeType, long FileLength, long Start, long End)> GetVideoStreamAsync(string videoUrl, string? rangeHeader);
    }
}
