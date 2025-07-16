using Org.BouncyCastle.Asn1.Ess;

namespace StreamingWebAPI.Models.DTO.WishlistDTOS
{
    public class WishlistCreateDTO
    {
        public string UserId { get; set; }
        public int ContentId { get; set; }
    }
}
