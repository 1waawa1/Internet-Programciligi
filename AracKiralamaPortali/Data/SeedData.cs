using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            if (!context.Database.GetMigrations().Any())
            {
                throw new InvalidOperationException(
                    "Migration bulunamadı! Package Manager Console'da önce 'Add-Migration Ilk' ve ardından 'Update-Database' komutlarını çalıştırın.");
            }
            await context.Database.MigrateAsync();

            foreach (var roleName in new[] { "Admin", "Musteri" })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            var admin = await userManager.FindByNameAsync("yonetici");
            if (admin == null)
            {
                admin = new AppUser { UserName = "yonetici", Email = "yonetici@kiralagit.com", FullName = "Sistem Yöneticisi", EmailConfirmed = true };
                await userManager.CreateAsync(admin, "Yonetici123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }
            var musteri = await userManager.FindByNameAsync("mehmet");
            if (musteri == null)
            {
                musteri = new AppUser
                {
                    UserName = "mehmet", Email = "mehmet@ornek.com", FullName = "Mehmet Kaya", PhoneNumber = "0555 111 22 33",
                    DriverLicenseNumber = "B-123456", LicenseDate = new DateTime(2015, 6, 1), EmailConfirmed = true
                };
                await userManager.CreateAsync(musteri, "Musteri123");
                await userManager.AddToRoleAsync(musteri, "Musteri");
            }

            if (await context.Cars.AnyAsync())
                return;

            var renault = new Brand { Name = "Renault" };
            var fiat = new Brand { Name = "Fiat" };
            var toyota = new Brand { Name = "Toyota" };
            var vw = new Brand { Name = "Volkswagen" };
            var hyundai = new Brand { Name = "Hyundai" };
            var bmw = new Brand { Name = "BMW" };
            var peugeot = new Brand { Name = "Peugeot" };
            context.Brands.AddRange(renault, fiat, toyota, vw, hyundai, bmw, peugeot);

            var ekonomik = new Segment { Name = "Ekonomik", Description = "Düşük yakıt tüketimi, uygun fiyat" };
            var kompakt = new Segment { Name = "Kompakt", Description = "Şehir içi ve kısa yolculuklar için" };
            var orta = new Segment { Name = "Orta Sınıf", Description = "Geniş bagaj, uzun yol konforu" };
            var suv = new Segment { Name = "SUV", Description = "Yüksek sürüş pozisyonu, aileler için" };
            var luks = new Segment { Name = "Lüks", Description = "Premium donanım ve konfor" };
            context.Segments.AddRange(ekonomik, kompakt, orta, suv, luks);

            var ist = new Location { Name = "İstanbul Havalimanı", City = "İstanbul", Address = "Tayakadın, Terminal Cd. No:1, Arnavutköy", Phone = "0212 000 00 01" };
            var saw = new Location { Name = "Sabiha Gökçen Havalimanı", City = "İstanbul", Address = "Sanayi, Pendik", Phone = "0216 000 00 02" };
            var esb = new Location { Name = "Ankara Esenboğa Havalimanı", City = "Ankara", Address = "Balıkhisar, Çubuk", Phone = "0312 000 00 03" };
            var adb = new Location { Name = "İzmir Adnan Menderes Havalimanı", City = "İzmir", Address = "Dokuz Eylül, Gaziemir", Phone = "0232 000 00 04" };
            var ayt = new Location { Name = "Antalya Havalimanı", City = "Antalya", Address = "Yenigöl, Muratpaşa", Phone = "0242 000 00 05" };
            context.Locations.AddRange(ist, saw, esb, adb, ayt);
            await context.SaveChangesAsync();

            Car C(Brand b, string model, int year, string plate, string fuel, string trans, int seat, decimal price, Segment s, Location l, string img, string desc) =>
                new Car { BrandId = b.Id, Model = model, Year = year, Plate = plate, FuelType = fuel, Transmission = trans, SeatCount = seat,
                          DailyPrice = price, SegmentId = s.Id, LocationId = l.Id, ImageUrl = "/img/cars/" + img + ".svg", Description = desc };

            var clio = C(renault, "Clio", 2023, "34 KG 101", "Benzin", "Manuel", 5, 1250, ekonomik, ist, "red", "Şehir içi kullanım için ekonomik ve pratik.");
            var egea = C(fiat, "Egea", 2024, "34 KG 102", "Dizel", "Manuel", 5, 1350, ekonomik, saw, "white", "Geniş bagajlı, düşük yakıt tüketimli sedan.");
            var corolla = C(toyota, "Corolla", 2023, "06 KG 103", "Hibrit", "Otomatik", 5, 1900, orta, esb, "silver", "Hibrit motor ile şehir içinde çok düşük tüketim.");
            var golf = C(vw, "Golf", 2022, "35 KG 104", "Benzin", "Otomatik", 5, 2100, kompakt, adb, "blue", "Kompakt sınıfın en sevilen modeli.");
            var tucson = C(hyundai, "Tucson", 2023, "07 KG 105", "Dizel", "Otomatik", 5, 2800, suv, ayt, "suv-white", "Aileler ve uzun yolculuklar için geniş SUV.");
            var bmw320 = C(bmw, "3.20i", 2023, "34 KG 106", "Benzin", "Otomatik", 5, 4500, luks, ist, "black", "Premium sürüş deneyimi.");
            var p2008 = C(peugeot, "2008", 2024, "06 KG 107", "Benzin", "Otomatik", 5, 2300, suv, esb, "suv-blue", "Kompakt SUV, yüksek sürüş pozisyonu.");
            var megane = C(renault, "Megane", 2023, "35 KG 108", "Dizel", "Otomatik", 5, 1800, kompakt, adb, "grey", "Konforlu ve ekonomik dizel.");
            var chr = C(toyota, "C-HR", 2024, "07 KG 109", "Hibrit", "Otomatik", 5, 2500, suv, ayt, "suv-red", "Hibrit crossover, şık tasarım.");
            var passat = C(vw, "Passat", 2022, "34 KG 110", "Dizel", "Otomatik", 5, 3200, orta, saw, "navy", "İş seyahatleri için geniş ve konforlu.");
            context.Cars.AddRange(clio, egea, corolla, golf, tucson, bmw320, p2008, megane, chr, passat);
            await context.SaveChangesAsync();

            Reservation R(Car car, Location from, Location to, DateTime start, int days, ReservationStatus status) => new Reservation
            {
                CarId = car.Id, UserId = musteri.Id, PickupLocationId = from.Id, ReturnLocationId = to.Id,
                StartDate = start.Date, EndDate = start.Date.AddDays(days), DayCount = days,
                DailyPrice = car.DailyPrice, TotalPrice = PriceHelper.Total(car.DailyPrice, start, start.AddDays(days)),
                Status = status, Created = start.AddDays(-5) < DateTime.Now ? start.AddDays(-5) : DateTime.Now.AddDays(-1)
            };
            context.Reservations.AddRange(
                R(corolla, esb, esb, DateTime.Today.AddDays(-30), 4, ReservationStatus.Tamamlandi),
                R(clio, ist, saw, DateTime.Today.AddDays(-2), 5, ReservationStatus.Kirada),
                R(tucson, ayt, ayt, DateTime.Today.AddDays(10), 7, ReservationStatus.Onaylandi),
                R(golf, adb, adb, DateTime.Today.AddDays(20), 3, ReservationStatus.Beklemede)
            );
            await context.SaveChangesAsync();
        }
    }
}
