using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdaYazilim.Models
{
    public class Sarki
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } = null!;

        public int AlbumId { get; set; }
        [ForeignKey("AlbumId")]
        public virtual Album Album { get; set; } = null!;

        public int SanatciId { get; set; }
        [ForeignKey("SanatciId")]
        public virtual Sanatci Sanatci { get; set; } = null!;

        public virtual ICollection<CalmaListesiSarkisi> CalmaListesiSarkilari { get; set; } = new List<CalmaListesiSarkisi>();
    }
}