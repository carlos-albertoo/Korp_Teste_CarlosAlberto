using BillingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingAPI.Data
{
    public class BillingDbContext : DbContext
    {
        // Construtor que recebe as opções de conexão (configuradas no Program.cs)
        public BillingDbContext(DbContextOptions<BillingDbContext> options) : base(options)
        {
        }

        // Estas propriedades representam as tabelas no banco de dados
        public DbSet<NotaFiscal> NotasFiscais { get; set; }
        public DbSet<ItemNotaFiscal> ItensNotaFiscal { get; set; }

        // Mapeamento extra (Opcional, mas recomendado para clareza)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Força o nome das tabelas no banco de dados
            modelBuilder.Entity<NotaFiscal>().ToTable("NotasFiscais");
            modelBuilder.Entity<ItemNotaFiscal>().ToTable("ItensNotaFiscal");

            // Configura o relacionamento entre NotaFiscal e ItemNotaFiscal
            modelBuilder.Entity<ItemNotaFiscal>()
                .HasOne<NotaFiscal>() // Um item pertence a uma nota
                .WithMany(n => n.Itens) // Uma nota tem muitos itens
                .HasForeignKey(i => i.NotaFiscalId);
        }
    }
}