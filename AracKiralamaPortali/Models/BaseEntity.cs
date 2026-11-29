namespace AracKiralamaPortali.Models
{
    // Tüm tablolarda ortak olan alanlar. GenericRepository<T> bu sınıftan türeyenlerle çalışır.
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime Updated { get; set; } = DateTime.Now;
    }
}
