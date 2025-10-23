using AdaYazilim.Data;
using AdaYazilim.Interfaces;
using AdaYazilim.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AdaYazilim.Services
{
    public class CalmaListesiService : ICalmaListesiService
    {
        private readonly MuzikDbContext _context;

        public CalmaListesiService(MuzikDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreatePlaylistWithRandomSongsAsync(int sarkiAdet, string ad)
        {
            if (sarkiAdet <= 0 || string.IsNullOrWhiteSpace(ad))
            {
                throw new ArgumentException("Şarkı adedi 0'dan büyük olmalı ve ad boş olamaz.");
            }

            int totalSongsInDb = await _context.Sarkilar.CountAsync();
            if (sarkiAdet > totalSongsInDb)
            {
                throw new InvalidOperationException($"İstenen şarkı adedi ({sarkiAdet}), veritabanındaki toplam şarkı adedinden ({totalSongsInDb}) fazla olamaz.");
            }

            var yeniListe = new CalmaListesi { Ad = ad };
            _context.CalmaListeleri.Add(yeniListe);
            await _context.SaveChangesAsync();

            var randomSongs = await _context.Sarkilar
                                           .OrderBy(s => Guid.NewGuid())
                                           .Take(sarkiAdet)
                                           .ToListAsync();

            foreach (var sarki in randomSongs)
            {
                var iliski = new CalmaListesiSarkisi
                {
                    CalmaListesiId = yeniListe.Id,
                    SarkiId = sarki.Id
                };
                _context.CalmaListesiSarkilari.Add(iliski);
            }

            await _context.SaveChangesAsync();

            return yeniListe.Id;
        }

        public async Task YenilePlaylistWithRandomSongsAsync(int calmaListesiId, int yeniSarkiAdet)
        {
            if (yeniSarkiAdet <= 0)
            {
                throw new ArgumentException("Yeni şarkı adedi 0'dan büyük olmalıdır.");
            }

            var calmaListesi = await _context.CalmaListeleri.FindAsync(calmaListesiId);
            if (calmaListesi == null)
            {
                throw new KeyNotFoundException($"ID'si {calmaListesiId} olan çalma listesi bulunamadı.");
            }

            var mevcutIliskiler = await _context.CalmaListesiSarkilari
                                               .Where(cls => cls.CalmaListesiId == calmaListesiId)
                                               .ToListAsync();

            _context.CalmaListesiSarkilari.RemoveRange(mevcutIliskiler);
            await _context.SaveChangesAsync();

            int totalSongsInDb = await _context.Sarkilar.CountAsync();
            if (yeniSarkiAdet > totalSongsInDb)
            {
                throw new InvalidOperationException($"İstenen yeni şarkı adedi ({yeniSarkiAdet}), veritabanındaki toplam şarkı adedinden ({totalSongsInDb}) fazla olamaz.");
            }


            var randomYeniSarkilar = await _context.Sarkilar
                                                  .OrderBy(s => Guid.NewGuid())
                                                  .Take(yeniSarkiAdet)
                                                  .ToListAsync();

            var yeniIliskiler = randomYeniSarkilar.Select(sarki => new CalmaListesiSarkisi
            {
                CalmaListesiId = calmaListesiId,
                SarkiId = sarki.Id
            }).ToList();

            _context.CalmaListesiSarkilari.AddRange(yeniIliskiler.DistinctBy(il => il.SarkiId));

            await _context.SaveChangesAsync();
        }
    }
}