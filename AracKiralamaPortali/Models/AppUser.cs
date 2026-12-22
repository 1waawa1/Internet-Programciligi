using Microsoft.AspNetCore.Identity;

namespace AracKiralamaPortali.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public string DriverLicenseNumber { get; set; }
        public DateTime? LicenseDate { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;

        public ICollection<Reservation> Reservations { get; set; }
    }
}
