using System.ComponentModel.DataAnnotations;

namespace StreamingWebAPI.Models.DTO.ContentDTOS
{
    public class ContentDTO
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Genre { get; set; }
        public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public TimeOnly? Duration { get; set; } = new TimeOnly(1, 30);
        public string Language { get; set; }
        public string ContentType { get; set; }

        public string VideoUrl480 { get; set; }
        public string VideoUrl720 { get; set; }
        public string VideoUrl1080 { get; set; }
 
        public string ThumbnailUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
