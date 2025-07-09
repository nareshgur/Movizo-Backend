namespace StreamingWebAPI.Services
{
    public interface IFfmpegService 
    {
        Task<bool> ConvertToResolutionAsync(string inputPath, string outputPath, string resolution);
    }
}
