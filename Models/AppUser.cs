using Microsoft.AspNetCore.Identity;

namespace simulation2.Models
{
    public class AppUser: IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}
