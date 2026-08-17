using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace InventoryAPI.Models
{
    public class Produto
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [MaxLength(100)]
        [JsonPropertyName("descricao")]
        public string Descricao { get; set; } = string.Empty; 

        [Required]
        [JsonPropertyName("saldo")]
        public int Saldo { get; set; } 

        
    }
}