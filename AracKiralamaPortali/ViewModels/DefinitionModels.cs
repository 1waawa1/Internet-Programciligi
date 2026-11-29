using System.ComponentModel.DataAnnotations;

namespace AracKiralamaPortali.ViewModels
{
    // Marka / Sınıf / Şube formları
    public class BrandModel
    {
        public int Id { get; set; }

        [Display(Name = "Marka Adı")]
        [Required(ErrorMessage = "Marka adı giriniz!")]
        [StringLength(50, ErrorMessage = "Marka adı en fazla 50 karakter olmalıdır!")]
        public string Name { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }

    public class SegmentModel
    {
        public int Id { get; set; }

        [Display(Name = "Sınıf Adı")]
        [Required(ErrorMessage = "Sınıf adı giriniz!")]
        [StringLength(50, ErrorMessage = "Sınıf adı en fazla 50 karakter olmalıdır!")]
        public string Name { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olmalıdır!")]
        public string Description { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }

    public class LocationModel
    {
        public int Id { get; set; }

        [Display(Name = "Şube Adı")]
        [Required(ErrorMessage = "Şube adı giriniz!")]
        [StringLength(100, ErrorMessage = "Şube adı en fazla 100 karakter olmalıdır!")]
        public string Name { get; set; }

        [Display(Name = "Şehir")]
        [Required(ErrorMessage = "Şehir giriniz!")]
        [StringLength(50)]
        public string City { get; set; }

        [Display(Name = "Adres")]
        [StringLength(250)]
        public string Address { get; set; }

        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
