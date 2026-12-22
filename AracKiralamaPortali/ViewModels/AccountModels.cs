using System.ComponentModel.DataAnnotations;

namespace AracKiralamaPortali.ViewModels
{
    public class LoginModel
    {
        [Display(Name = "Kullanıcı Adı veya E-Posta")]
        [Required(ErrorMessage = "Kullanıcı adı veya e-posta giriniz!")]
        public string UserName { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre giriniz!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }
    }

    public class RegisterModel
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olmalıdır!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı adı giriniz!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-30 karakter olmalıdır!")]
        [RegularExpression("^[a-zA-Z0-9._-]+$", ErrorMessage = "Kullanıcı adında Türkçe karakter ve boşluk kullanılamaz!")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Telefon giriniz!")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz!")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Ehliyet No")]
        [Required(ErrorMessage = "Ehliyet numarası giriniz!")]
        [StringLength(20, ErrorMessage = "En fazla 20 karakter!")]
        public string DriverLicenseNumber { get; set; }

        [Display(Name = "Ehliyet Alış Tarihi")]
        [Required(ErrorMessage = "Ehliyet alış tarihini giriniz!")]
        [DataType(DataType.Date)]
        public DateTime? LicenseDate { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre giriniz!")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Şifre Tekrar")]
        [Required(ErrorMessage = "Şifreyi tekrar giriniz!")]
        [Compare("Password", ErrorMessage = "Şifreler uyuşmuyor!")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }

    public class ProfileEditModel
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Telefon giriniz!")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz!")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Ehliyet No")]
        [Required(ErrorMessage = "Ehliyet numarası giriniz!")]
        [StringLength(20)]
        public string DriverLicenseNumber { get; set; }

        [Display(Name = "Ehliyet Alış Tarihi")]
        [Required(ErrorMessage = "Ehliyet alış tarihini giriniz!")]
        [DataType(DataType.Date)]
        public DateTime? LicenseDate { get; set; }
    }

    public class ChangePasswordModel
    {
        [Display(Name = "Mevcut Şifre")]
        [Required(ErrorMessage = "Mevcut şifrenizi giriniz!")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Display(Name = "Yeni Şifre")]
        [Required(ErrorMessage = "Yeni şifre giriniz!")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır!")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Display(Name = "Yeni Şifre Tekrar")]
        [Required(ErrorMessage = "Yeni şifreyi tekrar giriniz!")]
        [Compare("NewPassword", ErrorMessage = "Şifreler uyuşmuyor!")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
