using System.ComponentModel.DataAnnotations;

namespace BillingAPI.Models
{
    public class ItemNotaFiscal
    {
        [Key]
        public int Id { get; set; }

        public int NotaFiscalId { get; set; }

        public NotaFiscal? NotaFiscal { get; set; }

        [Required]
        public int ProdutoId { get; set; } // Guarda o ID do produto que está no microsserviço de Estoque

        [Required]
        public int Quantidade { get; set; }
    }
}