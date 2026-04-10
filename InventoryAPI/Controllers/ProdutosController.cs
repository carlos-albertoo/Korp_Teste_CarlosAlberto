using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly InventoryDbContext _context;

        public ProdutosController(InventoryDbContext context)
        {
            _context = context;
        }

        // GET: api/produtos (Devolve todos os produtos para a tabela do Angular)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            return await _context.Produtos.ToListAsync();
        }

        // POST: api/produtos (Para o Angular cadastrar um produto novo)
        [HttpPost]
        public async Task<ActionResult<Produto>> PostProduto(Produto produto)
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, produto);
        }

        // GET: api/produtos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetProduto(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return NotFound();
            return produto;
        }

        // POST: api/produtos/{id}/abater-estoque (Consumido pela BillingAPI)
        [HttpPost("{id}/abater-estoque")]
        public async Task<IActionResult> AbaterEstoque(int id, [FromBody] int quantidade)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return NotFound("Produto não encontrado.");

            if (produto.Saldo < quantidade) 
                return BadRequest($"Saldo insuficiente para o produto {produto.Descricao}.");

            produto.Saldo -= quantidade;
            
            // BÔNUS: Tratamento de Concorrência
            // Se duas requisições tentarem atualizar o mesmo saldo exato ao mesmo tempo,
            // o EF Core lançará esta exceção devido ao campo RowVersion que criamos.
            try 
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict("O estoque deste produto foi alterado por outra transação simultânea. Tente novamente.");
            }

            return Ok(produto);
        }
    }
}