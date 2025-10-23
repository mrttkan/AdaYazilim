using AdaYazilim.Models;
using Microsoft.EntityFrameworkCore;
namespace AdaYazilim.Data
{
    public class MuzikDbContext : DbContext
    {
        public MuzikDbContext(DbContextOptions<MuzikDbContext> options) : base(options)
        {
        }
        public DbSet<Sanatci> Sanatcilar { get; set; } = null!;
        public DbSet<Album> Albumler { get; set; } = null!;
        public DbSet<Sarki> Sarkilar { get; set; } = null!;
        public DbSet<CalmaListesi> CalmaListeleri { get; set; } = null!;
        public DbSet<CalmaListesiSarkisi> CalmaListesiSarkilari { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CalmaListesiSarkisi>()
                .HasIndex(cls => new { cls.CalmaListesiId, cls.SarkiId })
                .IsUnique();
            modelBuilder.Entity<Sarki>()
                .HasOne(s => s.Sanatci)
                .WithMany() 
                .HasForeignKey(s => s.SanatciId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}