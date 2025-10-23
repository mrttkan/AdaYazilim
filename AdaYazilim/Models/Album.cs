using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AdaYazilim.Models
{
    public class Album
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } = null!;

        public DateTime? CikisTarihi { get; set; }

        public int SanatciId { get; set; } 
        [ForeignKey("SanatciId")]
        public virtual Sanatci Sanatci { get; set; } = null!;

        public virtual ICollection<Sarki> Sarkilar { get; set; } = new List<Sarki>();
    }
}