using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Data
{
    // Code-First: veritabanı tabloları bu sınıftaki DbSet'lerden oluşturulur.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Segment> Segments { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<User>().Property(x => x.UserName).IsRequired().HasMaxLength(30);
            builder.Entity<User>().HasIndex(x => x.UserName).IsUnique();
            builder.Entity<User>().Property(x => x.FullName).IsRequired().HasMaxLength(100);
            builder.Entity<User>().Property(x => x.Email).IsRequired().HasMaxLength(100);
            builder.Entity<User>().HasIndex(x => x.Email).IsUnique();
            builder.Entity<User>().Property(x => x.Phone).HasMaxLength(20);
            builder.Entity<User>().Property(x => x.DriverLicenseNumber).HasMaxLength(20);
            builder.Entity<User>().Property(x => x.PasswordHash).IsRequired();
            builder.Entity<User>().Property(x => x.Role).IsRequired().HasMaxLength(20);

            // ---- Alanlar ----
            builder.Entity<Brand>().Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Entity<Brand>().HasIndex(x => x.Name).IsUnique();

            builder.Entity<Segment>().Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Entity<Segment>().Property(x => x.Description).HasMaxLength(250);

            builder.Entity<Location>().Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Entity<Location>().Property(x => x.City).IsRequired().HasMaxLength(50);
            builder.Entity<Location>().Property(x => x.Address).HasMaxLength(250);
            builder.Entity<Location>().Property(x => x.Phone).HasMaxLength(20);

            builder.Entity<Car>().Property(x => x.Model).IsRequired().HasMaxLength(50);
            builder.Entity<Car>().Property(x => x.Plate).IsRequired().HasMaxLength(15);
            builder.Entity<Car>().HasIndex(x => x.Plate).IsUnique();
            builder.Entity<Car>().Property(x => x.FuelType).IsRequired().HasMaxLength(20);
            builder.Entity<Car>().Property(x => x.Transmission).IsRequired().HasMaxLength(20);
            builder.Entity<Car>().Property(x => x.ImageUrl).HasMaxLength(250);
            builder.Entity<Car>().Property(x => x.Description).HasMaxLength(1000);
            // Para alanları: toplam 18 basamak, virgülden sonra 2 basamak
            builder.Entity<Car>().Property(x => x.DailyPrice).HasPrecision(18, 2);

            builder.Entity<Reservation>().Property(x => x.DailyPrice).HasPrecision(18, 2);
            builder.Entity<Reservation>().Property(x => x.TotalPrice).HasPrecision(18, 2);
            builder.Entity<Reservation>().Property(x => x.Note).HasMaxLength(500);


            // ---- İlişkiler ----
            // Araç kiralamada kayıtlar silinmemeli (muhasebe/geçmiş). Bu yüzden tüm ilişkiler Restrict:
            // rezervasyonu olan araç, aracı olan marka/şube vb. silinemez; pasif yapılır.
            builder.Entity<Car>()
                .HasOne(x => x.Brand).WithMany(x => x.Cars)
                .HasForeignKey(x => x.BrandId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Car>()
                .HasOne(x => x.Segment).WithMany(x => x.Cars)
                .HasForeignKey(x => x.SegmentId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Car>()
                .HasOne(x => x.Location).WithMany(x => x.Cars)
                .HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reservation>()
                .HasOne(x => x.Car).WithMany(x => x.Reservations)
                .HasForeignKey(x => x.CarId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Reservation>()
                .HasOne(x => x.User).WithMany(x => x.Reservations)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            // Rezervasyonda Location tablosuna iki ayrı ilişki var: alış ve dönüş şubesi.
            // EF hangisinin hangisi olduğunu bilsin diye ikisini de ayrı ayrı tanımlıyoruz.
            builder.Entity<Reservation>()
                .HasOne(x => x.PickupLocation).WithMany()
                .HasForeignKey(x => x.PickupLocationId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Reservation>()
                .HasOne(x => x.ReturnLocation).WithMany()
                .HasForeignKey(x => x.ReturnLocationId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
