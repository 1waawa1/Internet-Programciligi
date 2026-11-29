using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Repositories
{
    public class LocationRepository : GenericRepository<Location>
    {
        public LocationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Location>> GetListWithCarsAsync()
        {
            return await _dbSet.Include(x => x.Cars).OrderBy(x => x.City).ThenBy(x => x.Name).ToListAsync();
        }

        public async Task<List<Location>> GetActiveListAsync()
        {
            return await _dbSet.Where(x => x.IsActive).OrderBy(x => x.City).ThenBy(x => x.Name).ToListAsync();
        }

        // Şubede araç veya rezervasyon kaydı varsa silinemez
        public async Task<bool> IsInUseAsync(int id)
        {
            return await _context.Cars.AnyAsync(x => x.LocationId == id)
                || await _context.Reservations.AnyAsync(x => x.PickupLocationId == id || x.ReturnLocationId == id);
        }
    }
}
