using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace AracKiralamaPortali.ViewModels
{
    public class CarModel
    {
        public int Id { get; set; }

        [Display(Name = "Marka")]
        [Required(ErrorMessage = "Marka seçiniz!")]
        public int? BrandId { get; set; }

        [Display(Name = "Model")]
        [Required(ErrorMessage = "Model giriniz!")]
        [StringLength(50)]
        public string Model { get; set; }

        [Display(Name = "Model Yılı")]
        [Required(ErrorMessage = "Model yılı giriniz!")]
        [Range(2000, 2030, ErrorMessage = "Model yılı 2000-2030 arasında olmalıdır!")]
        public int? Year { get; set; }

        [Display(Name = "Plaka")]
        [Required(ErrorMessage = "Plaka giriniz!")]
        [StringLength(15)]
        [RegularExpression(@"^\d{2}\s?[A-Za-z]{1,3}\s?\d{2,4}$", ErrorMessage = "Geçerli bir plaka giriniz! (Örn: 34 ABC 123)")]
        public string Plate { get; set; }

        [Display(Name = "Yakıt")]
        [Required(ErrorMessage = "Yakıt türü seçiniz!")]
        public string FuelType { get; set; }

        [Display(Name = "Vites")]
        [Required(ErrorMessage = "Vites türü seçiniz!")]
        public string Transmission { get; set; }

        [Display(Name = "Koltuk Sayısı")]
        [Required(ErrorMessage = "Koltuk sayısı giriniz!")]
        [Range(2, 9, ErrorMessage = "Koltuk sayısı 2-9 arasında olmalıdır!")]
        public int? SeatCount { get; set; } = 5;

        [Display(Name = "Günlük Fiyat (₺)")]
        [Required(ErrorMessage = "Günlük fiyat giriniz!")]
        [Range(1, 100000, ErrorMessage = "Fiyat 1 - 100.000 ₺ arasında olmalıdır!")]
        public int? DailyPrice { get; set; }

        [Display(Name = "Sınıf")]
        [Required(ErrorMessage = "Sınıf seçiniz!")]
        public int? SegmentId { get; set; }

        [Display(Name = "Bulunduğu Şube")]
        [Required(ErrorMessage = "Şube seçiniz!")]
        public int? LocationId { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(1000)]
        public string Description { get; set; }

        [Display(Name = "Fotoğraf")]
        public IFormFile Image { get; set; }

        public string ImageUrl { get; set; }

        [Display(Name = "Aktif (kiralamaya açık)")]
        public bool IsActive { get; set; } = true;

        public List<SelectListItem> Brands { get; set; } = new();
        public List<SelectListItem> Segments { get; set; } = new();
        public List<SelectListItem> Locations { get; set; } = new();
    }

    public class CarListViewModel
    {
        public List<Car> Cars { get; set; } = new();
        public List<Location> Locations { get; set; } = new();
        public List<Segment> Segments { get; set; } = new();
        public List<Brand> Brands { get; set; } = new();

        public int? LocationId { get; set; }
        public int? SegmentId { get; set; }
        public int? BrandId { get; set; }
        public string Fuel { get; set; }
        public string Transmission { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public string Sort { get; set; }
    }

    public class HomeViewModel
    {
        public List<Location> Locations { get; set; } = new();
        public List<Segment> Segments { get; set; } = new();
        public List<Car> FeaturedCars { get; set; } = new();
    }
}
