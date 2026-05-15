using Albumm.Domain.Entities;
using Albumm.Domain.Interfaces;
using Albumm.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Albumm.Infrastructure.Repositories
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly AppDbContext _context;
        
        public AlbumRepository(AppDbContext context)
        {
            _context = context;
        }
 
        public async Task<IEnumerable<Album>> GetAllAsync(string? searchString)
        {
            var query = _context.Albums
                .Include(a => a.Songs)
                .Include(a => a.File)
                .Where(a => a.IsDelete == (byte)0);

            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(s => s.Name.Contains(searchString));

            return await query.ToListAsync();
        }

        public async Task<Album?> GetByIdAsync(int id)
        {
            return await _context.Albums
                .Include(a => a.Songs)
                .Include(a => a.File)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsDelete == (byte)0);
        }

        public async Task<int> CreateAsync(Album album)
        {
            _context.Albums.Add(album);
            await _context.SaveChangesAsync();
            return album.Id;
        }

        public async Task UpdateAsync(Album album)
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var album = await _context.Albums.FindAsync(id);
            if (album == null) return;

            album.IsDelete = (byte)1;
            album.UpdateBy = "AdminDelete";
            album.UpdateDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }
        
    }
}