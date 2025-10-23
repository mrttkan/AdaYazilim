using System.ComponentModel.DataAnnotations.Schema;

namespace AdaYazilim.Models
{
    public class CalmaListesiSarkisi
    {
        public int Id { get; set; }

        public int CalmaListesiId { get; set; }
        [ForeignKey("CalmaListesiId")]
        public virtual CalmaListesi CalmaListesi { get; set; } = null!;

        public int SarkiId { get; set; }
        [ForeignKey("SarkiId")]
        public virtual Sarki Sarki { get; set; } = null!;
    }
}