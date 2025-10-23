using AdaYazilim.Data;
using AdaYazilim.Interfaces;
using AdaYazilim.Models;
using Microsoft.EntityFrameworkCore;

namespace AdaYazilim.Repositories
{
    public class SanatciRepository : ISanatciRepository
    {
        private readonly MuzikDbContext _context;

        public SanatciRepository(MuzikDbContext context)
        {
            _context = context;
        }

        public async Task<Sanatci> AddAsync(Sanatci sanatci)
        {
            _context.Sanatcilar.Add(sanatci);
            await _context.SaveChangesAsync();
            return sanatci;
        }

        public async Task<int> AddSanatciGraphAsync(Sanatci sanatci)
        {
            _context.Sanatcilar.Add(sanatci);
            await _context.SaveChangesAsync();
            return sanatci.Id;
        }

        public async Task DeleteAsync(Sanatci sanatci)
        {
            _context.Sanatcilar.Remove(sanatci);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Sanatcilar.AnyAsync(s => s.Id == id);
        }

        public async Task<List<Sanatci>> GetAllAsync()
        {
            return await _context.Sanatcilar.ToListAsync();
        }

        public async Task<List<Album>> GetAlbumlerBySanatciIdAsync(int sanatciId)
        {
            return await _context.Albumler
                .Where(a => a.SanatciId == sanatciId)
                .ToListAsync();
        }

        public async Task<Sanatci?> GetByIdAsync(int id)
        {
            return await _context.Sanatcilar.FindAsync(id);
        }

        public async Task<Sanatci?> GetByIdDetayAsync(int id)
        {
            return await _context.Sanatcilar
                .Include(s => s.Albumler)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task UpdateAsync(Sanatci sanatci)
        {
            _context.Entry(sanatci).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}