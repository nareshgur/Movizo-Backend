using System.ComponentModel.DataAnnotations;

namespace StreamingWebAPI.Models
{
    public class WatchHistory
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        [Required]
        public int ContentId { get; set; }
        public Content Content { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeOnly WatchedDuration { get; set; }
    }
}
