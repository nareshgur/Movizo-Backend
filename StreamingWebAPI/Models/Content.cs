using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StreamingWebAPI.Models
{
    public class Content
    {
        [Key]
        public int Id { get; set; }


        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Genre { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public TimeOnly? Duration { get; set; } = new TimeOnly(1, 30);
        public string Language { get; set; }
        public string ContentType { get; set; }
        
        [NotMapped]
        public IFormFile? Video { get; set; }
        [Required]
        public string? ThumbnailUrl { get; set; }
        [Required]
        public string VideoUrl480 { get; set; }
        [Required]
        public string VideoUrl720 { get; set; }
        [Required]  
        public string VideoUrl1080 { get; set; }
        [NotMapped]
        public IFormFile? Thumbnail { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        }
}
