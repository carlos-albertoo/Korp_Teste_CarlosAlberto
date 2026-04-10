using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Produto
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [MaxLength(100)]
        public string Descricao { get; set; } = string.Empty; // <-- Corrigido aqui

        [Required]
        public int Saldo { get; set; } 

        // [Timestamp]
        // public byte[] RowVersion { get; set; } = Array.Empty<byte>(); // <-- Corrigido aqui
    }
}