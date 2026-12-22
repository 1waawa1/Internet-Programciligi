namespace AracKiralamaPortali.Models
{
    public class Car : BaseEntity
    {
        public string Model { get; set; }
        public int Year { get; set; }
        public string Plate { get; set; }
        public string FuelType { get; set; }
        public string Transmission { get; set; }
        public int SeatCount { get; set; }
        public decimal DailyPrice { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; }

        public int SegmentId { get; set; }
        public Segment Segment { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; }

        public ICollection<Reservation> Reservations { get; set; }
    }
}
