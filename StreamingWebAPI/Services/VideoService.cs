using System.Text.RegularExpressions;
using System.IO;
using Microsoft.Extensions.Logging;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Services
{
    public class VideoService : IVideoService
    {
        private readonly ILogger<VideoService> _logger;

        public VideoService(ILogger<VideoService> logger)
        {
            _logger = logger;
        }

        public async Task<(Stream?, string?, long, long, long)> GetVideoStreamAsync(string videoUrl, string? rangeHeader)
        {
            var fileName = Path.GetFileName(videoUrl);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Videos", fileName);
            var fileInfo = new FileInfo(filePath);

            if (!fileInfo.Exists)
            {
                _logger.LogError($"Video file not found at path: {filePath}");
                return (null, null, 0, 0, 0);
            }

            long totalLength = fileInfo.Length;
            long start = 0;
            long end = totalLength - 1;

            if (!string.IsNullOrEmpty(rangeHeader))
            {
                var match = Regex.Match(rangeHeader, @"bytes=(\d+)-(\d*)");
                if (match.Success)
                {
                    start = long.Parse(match.Groups[1].Value);
                    if (!string.IsNullOrEmpty(match.Groups[2].Value))
                    {
                        end = long.Parse(match.Groups[2].Value);
                    }
                }
            }

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            stream.Seek(start, SeekOrigin.Begin);

            return (stream, "video/mp4", totalLength, start, end);
        }
    }
}
