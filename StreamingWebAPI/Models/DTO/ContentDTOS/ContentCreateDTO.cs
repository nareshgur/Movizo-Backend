namespace StreamingWebAPI.Models.DTO.ContentDTOS
{
    public class ContentCreateDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public TimeOnly? Duration { get; set; } = new TimeOnly(1, 30);
        public string Language { get; set; }
        public string ContentType { get; set; }
        public IFormFile VideoFile { get; set; }
        public IFormFile ThumbnailFile { get; set; }
    }
}
