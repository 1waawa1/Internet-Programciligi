using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Repositories
{
    public class ReservationRepository : GenericRepository<Reservation>
    {
        public ReservationRepository(AppDbContext context) : base(context)
        {
        }

        private IQueryable<Reservation> DetailQuery()
        {
            return _dbSet.Include(x => x.Car).ThenInclude(c => c.Brand)
                         .Include(x => x.User)
                         .Include(x => x.PickupLocation)
                         .Include(x => x.ReturnLocation);
        }

        // Araç bu tarihlerde müsait mi? (iptal edilenler hariç, excludeId: düzenlenen rezervasyonun kendisi)
        public async Task<bool> IsCarAvailableAsync(int carId, DateTime start, DateTime end, int excludeId = 0)
        {
            var s = start.Date;
            var e = end.Date;
            return !await _dbSet.AnyAsync(r => r.CarId == carId && r.Id != excludeId
                                            && r.Status != ReservationStatus.Iptal
                                            && r.StartDate < e && s < r.EndDate);
        }

        public async Task<Reservation> GetDetailAsync(int id)
        {
            return await DetailQuery().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Reservation>> GetByUserAsync(int userId)
        {
            return await DetailQuery().Where(x => x.UserId == userId)
                                      .OrderByDescending(x => x.StartDate)
                                      .ToListAsync();
        }

        // Admin listesi: durum filtresi + plaka/müşteri araması
        public async Task<List<Reservation>> SearchAsync(ReservationStatus? status, string q)
        {
            var query = DetailQuery();
            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.Car.Plate.Contains(q) || x.User.UserName.Contains(q) || x.User.FullName.Contains(q));
            return await query.OrderByDescending(x => x.Created).ToListAsync();
        }

        public async Task<List<Reservation>> GetLatestAsync(int count)
        {
            return await DetailQuery().OrderByDescending(x => x.Created).Take(count).ToListAsync();
        }

        public async Task<int> CountByStatusAsync(ReservationStatus status)
        {
            return await _dbSet.CountAsync(x => x.Status == status);
        }

        // Bu ay başlayan, iptal edilmemiş rezervasyonların toplam tutarı
        public async Task<decimal> MonthlyRevenueAsync()
        {
            var first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var next = first.AddMonths(1);
            return await _dbSet.Where(x => x.Status != ReservationStatus.Iptal && x.StartDate >= first && x.StartDate < next)
                               .SumAsync(x => x.TotalPrice);
        }

        public async Task<int> CountByUserAsync(int userId)
        {
            return await _dbSet.CountAsync(x => x.UserId == userId);
        }
    }
}
