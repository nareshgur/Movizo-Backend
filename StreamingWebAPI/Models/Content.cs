namespace StreamingAppBackend.Models
{
    public class Content
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public TimeOnly Duration { get; set; }
        public string Language { get; set; }
        public string ContentType { get; set; }
        public string VideoUrl { get; set; }
        public string ThumbnailUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        

    }
}
