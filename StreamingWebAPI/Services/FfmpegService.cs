using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StreamingWebAPI.Configurations;
using StreamingWebAPI.Services;

public class FfmpegService : IFfmpegService
{
    private readonly ILogger<FfmpegService> _logger;
    private readonly string _ffmpegpath ;
    public FfmpegService(ILogger<FfmpegService> logger,IOptions<FFmpegSettings> config)
    {
        _logger = logger;
        _ffmpegpath = config.Value.FFmpegPath ;
    }

    public async Task<bool> ConvertToResolutionAsync(string inputPath, string outputPath, string resolution)
    {
        try
        {
            var resolutionMap = new Dictionary<string, string>
        {
            { "480p", "854:480" },
            { "720p", "1280:720" },
            { "1080p", "1920:1080" }
        };

            if (!resolutionMap.ContainsKey(resolution))
                throw new ArgumentException("Unsupported resolution");

            var size = resolutionMap[resolution];
            var args = $"-y -i \"{inputPath}\" -vf scale={size} -c:v libx264 -preset fast -crf 23 -c:a copy \"{outputPath}\"";

            var startInfo = new ProcessStartInfo
            {
                FileName = _ffmpegpath,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = startInfo };

            _logger.LogWarning($"[FFmpeg] Starting: {startInfo.FileName} {startInfo.Arguments}");

            var stdOutBuffer = new StringBuilder();
            var stdErrBuffer = new StringBuilder();

            process.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null) stdOutBuffer.AppendLine(e.Data);
            };

            process.ErrorDataReceived += (sender, e) =>
            {
                if (e.Data != null) stdErrBuffer.AppendLine(e.Data);
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            var timeout = Task.Delay(TimeSpan.FromSeconds(300000));
            var completed = await Task.WhenAny(process.WaitForExitAsync(), timeout);

            if (completed == timeout)
            {
                _logger.LogError("[FFmpeg] Timed out.");
                process.Kill(true);
                return false;
            }

            _logger.LogInformation($"[FFmpeg] ExitCode: {process.ExitCode} for {resolution}");
            _logger.LogDebug($"[FFmpeg STDOUT]: {stdOutBuffer}");
            _logger.LogError($"[FFmpeg STDERR]: {stdErrBuffer}");

            return process.ExitCode == 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[FFmpeg] Exception during conversion");
            return false;
        }
    }
}
