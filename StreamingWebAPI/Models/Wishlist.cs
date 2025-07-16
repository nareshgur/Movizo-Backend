using Org.BouncyCastle.Pkcs;
using System.ComponentModel.DataAnnotations;

namespace StreamingWebAPI.Models
{
    public class Wishlist
    {
        [Key]
        public int Id { get; set; } 

        public int ContentId { get; set; }

        public Content Content { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now;

    }
}
