using AdaYazilim.Data;
using AdaYazilim.Interfaces;
using AdaYazilim.Models;
using AdaYazilim.Utils;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AdaYazilim.Services
{
    public class SanatciService : ISanatciService
    {
        private readonly ISanatciRepository _sanatciRepo;
        private readonly MuzikDbContext _context;
        private static readonly Random _random = new Random();

        public SanatciService(ISanatciRepository sanatciRepository, MuzikDbContext context)
        {
            _sanatciRepo = sanatciRepository;
            _context = context;
        }

        public async Task<SanatciListeDto> CreateSanatciAsync(Sanatci sanatci)
        {
            var newSanatci = await _sanatciRepo.AddAsync(sanatci);
            return new SanatciListeDto
            {
                Id = newSanatci.Id,
                Ad = newSanatci.Ad,
                KurulusTarihi = newSanatci.KurulusTarihi
            };
        }

        public async Task<int> CreateRandomSanatciAsync(int albumAdet)
        {
            var sanatci = new Sanatci
            {
                Ad = RandomGenerator.GenerateRandomString(5),
                KurulusTarihi = RandomGenerator.GenerateRandomDate(),
                Albumler = new List<Album>()
            };

            for (int i = 0; i < albumAdet; i++)
            {
                var album = new Album
                {
                    Ad = RandomGenerator.GenerateRandomString(10),
                    CikisTarihi = RandomGenerator.GenerateRandomDate(),
                    Sarkilar = new List<Sarki>()
                };

                int sarkiSayisi = _random.Next(6, 16);
                for (int j = 0; j < sarkiSayisi; j++)
                {
                    var sarki = new Sarki
                    {
                        Ad = RandomGenerator.GenerateRandomString(15),
                        Sanatci = sanatci
                    };
                    album.Sarkilar.Add(sarki);
                }
                sanatci.Albumler.Add(album);
            }

            return await _sanatciRepo.AddSanatciGraphAsync(sanatci);
        }

        public async Task<bool> DeleteSanatciAsync(int id)
        {
            var sanatci = await _sanatciRepo.GetByIdAsync(id);
            if (sanatci == null)
            {
                return false;
            }
            await _sanatciRepo.DeleteAsync(sanatci);
            return true;
        }

        public async Task<List<SanatciListeDto>> GetAllSanatcilarAsync()
        {
            var sanatcilar = await _sanatciRepo.GetAllAsync();
            return sanatcilar.Select(s => new SanatciListeDto
            {
                Id = s.Id,
                Ad = s.Ad,
                KurulusTarihi = s.KurulusTarihi
            }).ToList();
        }

        public async Task<SanatciDetayDto?> GetSanatciDetayByIdAsync(int id)
        {
            var sanatci = await _sanatciRepo.GetByIdDetayAsync(id);
            if (sanatci == null)
            {
                return null;
            }

            var sanatciDto = new SanatciDetayDto
            {
                Id = sanatci.Id,
                Ad = sanatci.Ad,
                KurulusTarihi = sanatci.KurulusTarihi,
                Albumler = sanatci.Albumler.Select(a => new SanatciAlbumDto
                {
                    Id = a.Id,
                    Ad = a.Ad
                }).ToList()
            };
            return sanatciDto;
        }

        public async Task<bool> UpdateSanatciAsync(int id, Sanatci sanatciGuncel)
        {
            if (id != sanatciGuncel.Id)
            {
                return false;
            }

            try
            {
                await _sanatciRepo.UpdateAsync(sanatciGuncel);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _sanatciRepo.ExistsAsync(id))
                {
                    return false;
                }
                else
                {
                    throw;
                }
            }
            return true;
        }

        public async Task<Album?> CreateAlbumForSanatciAsync(int sanatciId, AlbumCreateDto albumDto)
        {
            if (!await _sanatciRepo.ExistsAsync(sanatciId))
            {
                return null;
            }

            var yeniAlbum = new Album
            {
                Ad = albumDto.Ad,
                CikisTarihi = albumDto.CikisTarihi,
                SanatciId = sanatciId
            };

            _context.Albumler.Add(yeniAlbum);
            await _context.SaveChangesAsync();
            return yeniAlbum;
        }

        public async Task<(bool SanatciVarMi, List<Album> Albumler)> GetAlbumlerBySanatciAsync(int sanatciId)
        {
            if (!await _sanatciRepo.ExistsAsync(sanatciId))
            {
                return (false, new List<Album>());
            }
            var albumler = await _sanatciRepo.GetAlbumlerBySanatciIdAsync(sanatciId);
            return (true, albumler);
        }

        public async Task<List<SanatciIstatistikDto>> GetSanatciIstatistikAsync()
        {
            var istatistikler = await _context.Sanatcilar
                .Select(s => new SanatciIstatistikDto
                {
                    SanatciAdi = s.Ad,
                    ToplamAlbumAdedi = s.Albumler.Count(),
                    ToplamSarkiAdedi = s.Albumler.SelectMany(a => a.Sarkilar).Count()
                })
                .OrderByDescending(ist => ist.ToplamSarkiAdedi)
                .ToListAsync();

            return istatistikler;
        }
    }
}