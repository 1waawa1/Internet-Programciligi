using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Repositories
{
    public class SegmentRepository : GenericRepository<Segment>
    {
        public SegmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Segment>> GetListWithCarsAsync()
        {
            return await _dbSet.Include(x => x.Cars).OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<List<Segment>> GetActiveListAsync()
        {
            return await _dbSet.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<bool> HasCarsAsync(int id)
        {
            return await _context.Cars.AnyAsync(x => x.SegmentId == id);
        }
    }
}
