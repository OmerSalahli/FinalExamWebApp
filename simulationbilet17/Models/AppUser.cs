using Microsoft.AspNetCore.Identity;

namespace simulationbilet17.Models
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }

        public string SurName { get; set; }
    }
}
