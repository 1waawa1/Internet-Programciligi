using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Repositories
{
    public class BrandRepository : GenericRepository<Brand>
    {
        public BrandRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Brand>> GetListWithCarsAsync()
        {
            return await _dbSet.Include(x => x.Cars).OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<List<Brand>> GetActiveListAsync()
        {
            return await _dbSet.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<bool> HasCarsAsync(int id)
        {
            return await _context.Cars.AnyAsync(x => x.BrandId == id);
        }

        public async Task<bool> NameExistsAsync(string name, int id = 0)
        {
            return await _dbSet.AnyAsync(x => x.Name == name && x.Id != id);
        }
    }
}
