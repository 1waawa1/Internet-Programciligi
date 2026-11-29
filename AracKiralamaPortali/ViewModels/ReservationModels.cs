using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace AracKiralamaPortali.ViewModels
{
    // Admin: yeni rezervasyon formu (müşteri, araç, tarihler, şubeler)
    public class ReservationModel
    {
        [Display(Name = "Müşteri")]
        [Required(ErrorMessage = "Müşteri seçiniz!")]
        public int? UserId { get; set; }

        [Display(Name = "Araç")]
        [Required(ErrorMessage = "Araç seçiniz!")]
        public int? CarId { get; set; }

        [Display(Name = "Alış Tarihi")]
        [Required(ErrorMessage = "Alış tarihi seçiniz!")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Dönüş Tarihi")]
        [Required(ErrorMessage = "Dönüş tarihi seçiniz!")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Alış Şubesi")]
        [Required(ErrorMessage = "Alış şubesi seçiniz!")]
        public int? PickupLocationId { get; set; }

        [Display(Name = "Dönüş Şubesi")]
        [Required(ErrorMessage = "Dönüş şubesi seçiniz!")]
        public int? ReturnLocationId { get; set; }

        [Display(Name = "Not")]
        [StringLength(500)]
        public string Note { get; set; }

        public List<SelectListItem> Users { get; set; } = new();
        public List<SelectListItem> Cars { get; set; } = new();
        public List<SelectListItem> Locations { get; set; } = new();
    }

    // AJAX fiyat hesaplama cevabı
    public class PriceResultModel
    {
        public bool Available { get; set; }
        public int DayCount { get; set; }
        public string DailyPrice { get; set; }
        public string TotalPrice { get; set; }
        public bool Discount { get; set; }
        public string Message { get; set; }
    }

    // AJAX isteklerine dönen ortak cevap
    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }

    public class DashboardViewModel
    {
        public int CarCount { get; set; }
        public int ActiveCarCount { get; set; }
        public int CustomerCount { get; set; }
        public int PendingCount { get; set; }
        public int RentedCount { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public List<Reservation> LatestReservations { get; set; } = new();
        public List<Reservation> TodayPickups { get; set; } = new();
    }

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

    // Kullanıcı ekleme / düzenleme formu. Düzenlemede şifre boş bırakılırsa değişmez.
    public class UserModel
    {
        public int Id { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı adı giriniz!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-30 karakter olmalıdır!")]
        [RegularExpression("^[a-zA-Z0-9._-]+$", ErrorMessage = "Kullanıcı adında Türkçe karakter ve boşluk kullanılamaz!")]
        public string UserName { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Display(Name = "Ehliyet No")]
        [StringLength(20)]
        public string DriverLicenseNumber { get; set; }

        [Display(Name = "Şifre")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Yetki")]
        [Required(ErrorMessage = "Yetki seçiniz!")]
        public string Role { get; set; } = "Musteri";

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
