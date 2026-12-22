namespace AracKiralamaPortali.Models
{
    public class Reservation : BaseEntity
    {
        public int CarId { get; set; }
        public Car Car { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }

        public int PickupLocationId { get; set; }
        public Location PickupLocation { get; set; }

        public int ReturnLocationId { get; set; }
        public Location ReturnLocation { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DayCount { get; set; }

        public decimal DailyPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Beklemede;
        public string Note { get; set; }
    }
}
