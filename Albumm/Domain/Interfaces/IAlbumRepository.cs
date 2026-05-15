using Albumm.Domain.Entities;

namespace Albumm.Domain.Interfaces
{
    public interface IAlbumRepository
    {
        Task<IEnumerable<Album>> GetAllAsync(string? searchString);
        Task<Album?> GetByIdAsync(int id);
        Task<int> CreateAsync(Album album);
        Task UpdateAsync(Album album);
        Task DeleteAsync(int id);
    }
}