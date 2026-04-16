using Microsoft.AspNetCore.Identity;

namespace HospitalSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = "";
        public string? JobTitle { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
