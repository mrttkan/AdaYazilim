using AdaYazilim.Models;

namespace AdaYazilim.Interfaces
{
    public interface ISanatciService
    {
        Task<List<SanatciListeDto>> GetAllSanatcilarAsync();
        Task<SanatciDetayDto?> GetSanatciDetayByIdAsync(int id);
        Task<SanatciListeDto> CreateSanatciAsync(Sanatci sanatci);
        Task<bool> UpdateSanatciAsync(int id, Sanatci sanatciGuncel);
        Task<bool> DeleteSanatciAsync(int id);
        Task<int> CreateRandomSanatciAsync(int albumAdet);
        Task<Album?> CreateAlbumForSanatciAsync(int sanatciId, AlbumCreateDto albumDto);
        Task<(bool SanatciVarMi, List<Album> Albumler)> GetAlbumlerBySanatciAsync(int sanatciId);
        Task<List<SanatciIstatistikDto>> GetSanatciIstatistikAsync();
    }
}