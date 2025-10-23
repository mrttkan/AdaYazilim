using System.ComponentModel.DataAnnotations;

namespace AdaYazilim.Models
{
    public class Sanatci
    {
        public int Id { get; set; } 

        [Required] 
        public string Ad { get; set; } = null!;

        public DateTime? KurulusTarihi { get; set; } 
        public virtual ICollection<Album> Albumler { get; set; } = new List<Album>();
    }
}