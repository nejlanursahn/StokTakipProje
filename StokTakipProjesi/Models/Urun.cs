using System.ComponentModel.DataAnnotations;

namespace StokTakipProjesi.Models
{
    public class Urun
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Ad { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Stok miktarı 0'dan küçük olamaz")]
        public int Stok { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Fiyat 0'dan küçük olamaz")]
        public decimal Fiyat { get; set; }
    }
}
