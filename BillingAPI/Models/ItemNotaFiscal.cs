using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BillingAPI.Models
{
    public class ItemNotaFiscal
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NotaFiscalId { get; set; }

        [JsonIgnore]
        public NotaFiscal? NotaFiscal { get; set; }

        [Required]
        [JsonPropertyName("produtoId")]
        public int ProdutoId { get; set; } // Guarda o ID do produto que está no microsserviço de Estoque

        [Required]
        [JsonPropertyName("quantidade")]
        public int Quantidade { get; set; }
    }
}