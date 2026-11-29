using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Repositories
{
    public class CarRepository : GenericRepository<Car>
    {
        public CarRepository(AppDbContext context) : base(context)
        {
        }

        public IQueryable<Car> GetListQuery()
        {
            return _dbSet.Include(x => x.Brand)
                         .Include(x => x.Segment)
                         .Include(x => x.Location);
        }

        // Araç arama: şube, sınıf, marka, yakıt, vites, tarih aralığında müsaitlik ve sıralama.
        // Tarih verilirse o tarihlerde iptal edilmemiş bir rezervasyonla çakışan araçlar listelenmez.
        public async Task<List<Car>> SearchAsync(int? locationId, int? segmentId, int? brandId, string fuel,
                                                 string transmission, DateTime? start, DateTime? end, string sort, bool onlyActive)
        {
            var query = GetListQuery();

            if (onlyActive)
                query = query.Where(x => x.IsActive && x.Brand.IsActive && x.Segment.IsActive && x.Location.IsActive);
            if (locationId.HasValue)
                query = query.Where(x => x.LocationId == locationId.Value);
            if (segmentId.HasValue)
                query = query.Where(x => x.SegmentId == segmentId.Value);
            if (brandId.HasValue)
                query = query.Where(x => x.BrandId == brandId.Value);
            if (!string.IsNullOrEmpty(fuel))
                query = query.Where(x => x.FuelType == fuel);
            if (!string.IsNullOrEmpty(transmission))
                query = query.Where(x => x.Transmission == transmission);

            if (start.HasValue && end.HasValue && end > start)
            {
                var s = start.Value.Date;
                var e = end.Value.Date;
                // İki tarih aralığı çakışır: (r.Start < e) VE (s < r.End)
                query = query.Where(x => !x.Reservations.Any(r => r.Status != ReservationStatus.Iptal
                                                              && r.StartDate < e && s < r.EndDate));
            }

            query = sort switch
            {
                "fiyat-artan" => query.OrderBy(x => x.DailyPrice),
                "fiyat-azalan" => query.OrderByDescending(x => x.DailyPrice),
                "yeni" => query.OrderByDescending(x => x.Year).ThenBy(x => x.DailyPrice),
                _ => query.OrderBy(x => x.DailyPrice)
            };
            return await query.ToListAsync();
        }

        public async Task<Car> GetDetailAsync(int id)
        {
            return await GetListQuery().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> PlateExistsAsync(string plate, int id = 0)
        {
            return await _dbSet.AnyAsync(x => x.Plate == plate && x.Id != id);
        }

        public async Task<bool> HasReservationsAsync(int id)
        {
            return await _context.Reservations.AnyAsync(x => x.CarId == id);
        }
    }
}
