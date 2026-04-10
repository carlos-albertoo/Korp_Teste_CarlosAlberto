using System.ComponentModel.DataAnnotations;

namespace BillingAPI.Models
{
    public enum StatusNota
    {
        Aberta, // Status inicial
        Fechada
    }

    public class NotaFiscal
    {
        [Key]
        public int Id { get; set; } // Numeração sequencial gerada pelo banco

        [Required]
        public StatusNota Status { get; set; } = StatusNota.Aberta; // Status

        // Relacionamento com os itens (produtos) da nota
        public List<ItemNotaFiscal> Itens { get; set; } = new List<ItemNotaFiscal>();
    }
}