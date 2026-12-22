namespace AracKiralamaPortali.Models
{
    public class Segment : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public ICollection<Car> Cars { get; set; }
    }
}
