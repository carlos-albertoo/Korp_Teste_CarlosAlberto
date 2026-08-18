using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BillingAPI.Data;
using BillingAPI.Models;

namespace BillingAPI.Controllers
{
    // Fixamos a rota no singular para casar exatamente com o Angular
    [Route("api/notafiscal")]
    [ApiController]
    public class NotasFiscaisController : ControllerBase
    {
        private readonly BillingDbContext _context;
        private readonly HttpClient _httpClient;

        public NotasFiscaisController(BillingDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
            
            // ATENÇÃO: Coloque aqui a URL exata do terminal da sua InventoryAPI (Estoque)
            _httpClient.BaseAddress = new Uri("http://localhost:5197"); 
        }

        // GET: api/notafiscal
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotaFiscal>>> GetNotas()
        {
            return await _context.NotasFiscais
                .Include(n => n.Itens)
                .OrderByDescending(n => n.Id)
                .ToListAsync();
        }

        // GET: api/notafiscal/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<NotaFiscal>> GetNota(int id)
        {
            var nota = await _context.NotasFiscais
                .Include(n => n.Itens)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (nota == null)
                return NotFound();

            return Ok(nota);
        }

        // POST: api/notafiscal (Cria a nota e já se comunica com o estoque)
        [HttpPost]
        public async Task<ActionResult<NotaFiscal>> EmitirEImprimirNota([FromBody] NotaFiscal nota)
        {
            if (nota == null)
                return BadRequest("Dados da nota fiscal são obrigatórios.");

            if (string.IsNullOrWhiteSpace(nota.NumeroNota))
                return BadRequest("O número da nota fiscal é obrigatório.");

            if (nota.Itens == null || !nota.Itens.Any())
                return BadRequest("A nota fiscal precisa ter pelo menos um item.");

            // Inicia a transação com o banco de dados
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                nota.Status = StatusNota.Aberta;
                nota.DataEmissao = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"));

                _context.NotasFiscais.Add(nota);
                await _context.SaveChangesAsync();

                foreach (var item in nota.Itens)
                {
                    try
                    {
                        var response = await _httpClient.PostAsJsonAsync($"/api/produtos/{item.ProdutoId}/abater-estoque", item.Quantidade);

                        if (!response.IsSuccessStatusCode)
                        {
                            var erro = await response.Content.ReadAsStringAsync();
                            
                            // Se a chamada para o estoque falhar, desfaz a transação e retorna o erro
                            await transaction.RollbackAsync();
                            return BadRequest($"Erro ao abater o estoque do produto ID {item.ProdutoId}: {erro}");
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        // Se o serviço de estoque estiver indisponível, desfaz a transação e retorna o erro
                        await transaction.RollbackAsync();
                        return StatusCode(503, new 
                        { 
                            Message = "O Serviço de Estoque está temporariamente indisponível. A nota fiscal não foi emitida.",
                            Error = ex.Message
                        });
                    }
                }

                nota.Status = StatusNota.Fechada;
                await _context.SaveChangesAsync();

                // Se tudo deu certo, confirma a transação
                await transaction.CommitAsync();

                return CreatedAtAction(nameof(GetNota), new { id = nota.Id }, nota);
            }
            catch(Exception ex)
            {
                // Se qualquer outra exceção ocorrer, desfaz a transação
                await transaction.RollbackAsync();
                return StatusCode(500, new 
                { 
                    Message = "Ocorreu um erro inesperado ao emitir a nota fiscal. A operação foi cancelada.",
                    Error = ex.Message
                });
            }
        }

        // PUT: api/notafiscal/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutNota(int id, [FromBody] NotaFiscal nota)
        {
            if (nota == null)
                return BadRequest("Dados da nota fiscal são obrigatórios.");

            if (id != nota.Id)
                return BadRequest("O id da rota não confere com o id da nota enviada.");

            var notaExistente = await _context.NotasFiscais
                .Include(n => n.Itens)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (notaExistente == null)
                return NotFound();

            notaExistente.NumeroNota = nota.NumeroNota;
            notaExistente.DataEmissao = nota.DataEmissao;
            notaExistente.Status = nota.Status;

            _context.ItensNotaFiscal.RemoveRange(notaExistente.Itens);

            foreach (var item in nota.Itens)
            {
                notaExistente.Itens.Add(new ItemNotaFiscal
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    NotaFiscalId = notaExistente.Id
                });
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.NotasFiscais.AnyAsync(n => n.Id == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        // POST: api/notafiscal/{id}/imprimir
        [HttpPost("{id:int}/imprimir")]
        public async Task<ActionResult<NotaFiscal>> ImprimirNota(int id)
        {
            var nota = await _context.NotasFiscais
                .Include(n => n.Itens)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (nota == null)
                return NotFound();

            return Ok(nota);
        }

        // DELETE: api/notafiscal/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteNota(int id)
        {
            var notaParaExcluir = await _context.NotasFiscais
                .Include(n => n.Itens)
                .FirstOrDefaultAsync(n => n.Id == id);
    
            if (notaParaExcluir == null)
                return NotFound();
    
            // Inicia a transação para garantir a consistência
            using var transaction = await _context.Database.BeginTransactionAsync();
    
            try
            {
                // 1. Repor o estoque de cada item antes de excluir a nota
                foreach (var item in notaParaExcluir.Itens)
                {
                    try
                    {
                        // Assumindo que existe um endpoint para repor o estoque na InventoryAPI
                        var response = await _httpClient.PostAsJsonAsync($"/api/produtos/{item.ProdutoId}/repor-estoque", item.Quantidade);
    
                        if (!response.IsSuccessStatusCode)
                        {
                            var erro = await response.Content.ReadAsStringAsync();
                            await transaction.RollbackAsync();
                            return BadRequest($"Erro ao repor o estoque do produto ID {item.ProdutoId}: {erro}");
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        await transaction.RollbackAsync();
                        return StatusCode(503, new { Message = "O Serviço de Estoque está indisponível. A nota não foi excluída.", Error = ex.Message });
                    }
                }
    
                // 2. Se tudo correu bem, excluir a nota e seus itens
                _context.NotasFiscais.Remove(notaParaExcluir);
                await _context.SaveChangesAsync();
    
                // 3. Confirma a transação
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "Ocorreu um erro inesperado ao excluir a nota.", Error = ex.Message });
            }
    
            return NoContent();
        }
    }
}