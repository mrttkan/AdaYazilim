using AdaYazilim.Models;

namespace AdaYazilim.Interfaces
{
    public interface ISanatciRepository
    {
        Task<List<Sanatci>> GetAllAsync();
        Task<Sanatci?> GetByIdAsync(int id);
        Task<Sanatci?> GetByIdDetayAsync(int id);
        Task<Sanatci> AddAsync(Sanatci sanatci);
        Task UpdateAsync(Sanatci sanatci);
        Task DeleteAsync(Sanatci sanatci);
        Task<bool> ExistsAsync(int id);
        Task<int> AddSanatciGraphAsync(Sanatci sanatci);
        Task<List<Album>> GetAlbumlerBySanatciIdAsync(int sanatciId);
    }
}