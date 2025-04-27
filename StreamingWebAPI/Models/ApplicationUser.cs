using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StreamingWebAPI.Models
{
    public class ApplicationUser : IdentityUser

    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? JoinedDate { get; set; } = DateTime.Now;
        public bool IsVerified { get; set; } = true;
        
        [JsonIgnore]
        public IEnumerable<Notification> Notifications { get; set; }
        public Subscription Subscription { get; set; }
        public IEnumerable<WatchHistory> WatchHistory { get; set; }
        public IEnumerable<Payment> Payments { get; set; }

    }
}
