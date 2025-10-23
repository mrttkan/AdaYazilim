using System.ComponentModel.DataAnnotations;

namespace AdaYazilim.Models
{
    public class CalmaListesi
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } = null!;

        public virtual ICollection<CalmaListesiSarkisi> CalmaListesiSarkilari { get; set; } = new List<CalmaListesiSarkisi>();
    }
}