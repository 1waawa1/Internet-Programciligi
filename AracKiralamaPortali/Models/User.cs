namespace AracKiralamaPortali.Models
{
    // Kullanıcı tablosu (yöneticiler ve müşteriler).
    // Şifre açık metin değil, hash'lenmiş olarak saklanır (PasswordHash).
    // Role: "Admin" veya "Musteri". Giriş yapınca cookie'ye rol olarak yazılır.
    // IsActive (BaseEntity): false ise kullanıcı giriş yapamaz.
    public class User : BaseEntity
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string DriverLicenseNumber { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } = "Musteri";

        public ICollection<Reservation> Reservations { get; set; }
    }
}
