namespace AdaYazilim.Interfaces
{
    public interface ICalmaListesiService
    {
        Task<int> CreatePlaylistWithRandomSongsAsync(int sarkiAdet, string ad);
        Task YenilePlaylistWithRandomSongsAsync(int calmaListesiId, int yeniSarkiAdet);
    }
}