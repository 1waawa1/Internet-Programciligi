using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace AracKiralamaPortali.ViewModels
{
    public class ReservationModel
    {
        public int CarId { get; set; }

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
    }

    public class CarDetailViewModel
    {
        public Car Car { get; set; }
        public ReservationModel Reservation { get; set; } = new();
        public List<SelectListItem> Locations { get; set; } = new();
    }

    public class PriceResultModel
    {
        public bool Available { get; set; }
        public int DayCount { get; set; }
        public string DailyPrice { get; set; }
        public string TotalPrice { get; set; }
        public bool Discount { get; set; }
        public string Message { get; set; }
    }

    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }

    public class ProfileViewModel
    {
        public AppUser User { get; set; }
        public List<Reservation> Reservations { get; set; } = new();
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

    public class UserModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime Created { get; set; }
        public bool IsLocked { get; set; }
        public int ReservationCount { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class UserRoleModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public List<RoleCheckModel> Roles { get; set; } = new();
    }

    public class RoleCheckModel
    {
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }

    public class RoleModel
    {
        public string Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol adı giriniz!")]
        [StringLength(30, ErrorMessage = "Rol adı en fazla 30 karakter olmalıdır!")]
        public string Name { get; set; }

        public int UserCount { get; set; }
    }
}
