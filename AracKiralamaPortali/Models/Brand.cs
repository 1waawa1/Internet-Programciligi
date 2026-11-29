namespace AracKiralamaPortali.Models
{
    // Marka: Renault, Toyota, BMW...
    public class Brand : BaseEntity
    {
        public string Name { get; set; }

        public ICollection<Car> Cars { get; set; }
    }
}
