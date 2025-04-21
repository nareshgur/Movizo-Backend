using Microsoft.AspNetCore.Identity;

namespace StreamingWebAPI.Models
{
    public class ApplicationUser : IdentityUser

    {
        public string Name { get; set; }
    }
}
