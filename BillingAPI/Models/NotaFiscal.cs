using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BillingAPI.Models
{
    public enum StatusNota
    {
        Aberta, 
        Fechada
    }

    public class NotaFiscal
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [MaxLength(50)]
        [JsonPropertyName("numeroNota")]
        public string NumeroNota { get; set; } = string.Empty;

        [JsonPropertyName("dataEmissao")]
        public DateTime DataEmissao { get; set; } = DateTime.UtcNow;

        [Required]
        public StatusNota Status { get; set; } = StatusNota.Aberta; 

        public List<ItemNotaFiscal> Itens { get; set; } = new List<ItemNotaFiscal>();
    }
}