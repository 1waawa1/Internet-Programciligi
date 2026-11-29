namespace AracKiralamaPortali.Models
{
    public class Reservation : BaseEntity
    {
        public int CarId { get; set; }
        public Car Car { get; set; }

        // Rezervasyonu yapılan müşteri
        public int UserId { get; set; }
        public User User { get; set; }

        // Aracın teslim alınacağı ve bırakılacağı şubeler (aynı tabloya iki ayrı ilişki)
        public int PickupLocationId { get; set; }
        public Location PickupLocation { get; set; }

        public int ReturnLocationId { get; set; }
        public Location ReturnLocation { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DayCount { get; set; }

        // Fiyat rezervasyon anında sabitlenir; araç fiyatı sonradan değişse bile bu kayıt değişmez
        public decimal DailyPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Beklemede;
        public string Note { get; set; }
    }
}
