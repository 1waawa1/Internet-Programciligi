namespace AracKiralamaPortali.Models
{
    // Şube / teslim noktası: İstanbul Havalimanı, Ankara Esenboğa...
    public class Location : BaseEntity
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }

        public ICollection<Car> Cars { get; set; }
    }
}
