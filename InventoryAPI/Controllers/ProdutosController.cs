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

        // GET: api/produtos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            return await _context.Produtos.ToListAsync();
        }

        // GET: api/produtos/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Produto>> GetProduto(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                return NotFound();

            return produto;
        }

        // POST: api/produtos
        [HttpPost]
        public async Task<ActionResult<Produto>> PostProduto([FromBody] Produto produto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, produto);
        }

        // PUT: api/produtos/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutProduto(int id, [FromBody] Produto produto)
        {
            if (id != produto.Id)
                return BadRequest("O id da rota não confere com o id do produto enviado.");

            var produtoExistente = await _context.Produtos.FindAsync(id);
            if (produtoExistente == null)
                return NotFound();

            produtoExistente.Descricao = produto.Descricao;
            produtoExistente.Saldo = produto.Saldo;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Produtos.AnyAsync(p => p.Id == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        // DELETE: api/produtos/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduto(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                return NotFound();

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/produtos/{id}/abater-estoque (Consumido pela BillingAPI)
        [HttpPost("{id:int}/abater-estoque")]
        public async Task<IActionResult> AbaterEstoque(int id, [FromBody] int quantidade)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                return NotFound("Produto não encontrado.");

            if (produto.Saldo < quantidade)
                return BadRequest($"Saldo insuficiente para o produto {produto.Descricao}.");

            produto.Saldo -= quantidade;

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