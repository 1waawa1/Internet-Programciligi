using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Repositories
{
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        // Giriş için: kullanıcı adı veya e-posta ile arama
        public async Task<User> GetByUserNameOrEmailAsync(string value)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.UserName == value || x.Email == value);
        }

        public async Task<List<User>> GetListWithReservationsAsync()
        {
            return await _dbSet.Include(x => x.Reservations).OrderBy(x => x.FullName).ToListAsync();
        }

        public async Task<List<User>> GetActiveCustomersAsync()
        {
            return await _dbSet.Where(x => x.Role == "Musteri" && x.IsActive).OrderBy(x => x.FullName).ToListAsync();
        }

        public async Task<int> CustomerCountAsync()
        {
            return await _dbSet.CountAsync(x => x.Role == "Musteri");
        }

        public async Task<bool> UserNameExistsAsync(string userName, int id = 0)
        {
            return await _dbSet.AnyAsync(x => x.UserName == userName && x.Id != id);
        }

        public async Task<bool> EmailExistsAsync(string email, int id = 0)
        {
            return await _dbSet.AnyAsync(x => x.Email == email && x.Id != id);
        }

        // Kullanıcı silinmeden önce rezervasyonları silinir (ilişki Restrict olduğu için)
        public async Task DeleteWithReservationsAsync(int id)
        {
            var reservations = await _context.Reservations.Where(x => x.UserId == id).ToListAsync();
            _context.Reservations.RemoveRange(reservations);

            var user = await _dbSet.FindAsync(id);
            if (user != null)
                _dbSet.Remove(user);

            await _context.SaveChangesAsync();
        }
    }
}
