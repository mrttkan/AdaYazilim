using System.ComponentModel.DataAnnotations;

namespace AdaYazilim.Models
{
    public class SumRequest
    {
        public int A { get; set; }
        public int B { get; set; }
    }

    public class AlbumCreateDto
    {
        [Required]
        public string Ad { get; set; } = null!;
        public DateTime? CikisTarihi { get; set; }
    }

    public class SanatciAlbumDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
    }

    public class SanatciDetayDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
        public DateTime? KurulusTarihi { get; set; }
        public List<SanatciAlbumDto> Albumler { get; set; } = new List<SanatciAlbumDto>();
    }

    public class SanatciListeDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
        public DateTime? KurulusTarihi { get; set; }
    }

    public class AddSarkiToAlbumRequestDto
    {
        [Required]
        public string Ad { get; set; } = null!;
    }

    public class AlbumListeDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
        public DateTime? CikisTarihi { get; set; }
        public string? SanatciAdi { get; set; }
    }

    public class UpdateSarkiRequestDto
    {
        [Required]
        public string Ad { get; set; } = null!;
    }

    public class SarkiListeDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
        public string? AlbumAdi { get; set; }
        public string? SanatciAdi { get; set; }
    }

    public class AddSarkiRequestDto
    {
        [Required]
        public int SarkiId { get; set; }
    }

    public class SarkiDetayDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
    }

    public class CalmaListesiDetayDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
        public List<SarkiDetayDto> Sarkilar { get; set; } = new List<SarkiDetayDto>();
    }

    public class CalmaListesiCreateDto
    {
        [Required]
        public string Ad { get; set; } = null!;
    }
    public class GenerateSanatciRequest
    {
        public int AlbumAdet { get; set; }
    }

    public class CreateRandomPlaylistRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Şarkı adedi 0'dan büyük olmalıdır.")]
        public int SarkiAdet { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Çalma listesi adı boş olamaz.")]
        public string Ad { get; set; } = null!;
    }

    public class CalmaListesiYenileRequestDto
    {
        [Required(ErrorMessage = "Çalma listesi ID'si gereklidir.")]
        public int CalmaListesiId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Yeni şarkı adedi 0'dan büyük olmalıdır.")]
        public int YeniSarkiAdet { get; set; }
    }

    // Mail Gönderilecen Kısım Servis 4
    public class SanatciIstatistikDto
    {
        public string SanatciAdi { get; set; } = null!;
        public int ToplamAlbumAdedi { get; set; }
        public int ToplamSarkiAdedi { get; set; }
    }
}