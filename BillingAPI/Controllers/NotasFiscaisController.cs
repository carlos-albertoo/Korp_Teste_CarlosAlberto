using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BillingAPI.Data;
using BillingAPI.Models;

namespace BillingAPI.Controllers
{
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
            
            _httpClient.BaseAddress = new Uri("http://localhost:5197"); 
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotaFiscal>>> GetNotas()
        {
            return await _context.NotasFiscais
                .Include(n => n.Itens)
                .OrderByDescending(n => n.Id)
                .ToListAsync();
        }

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

        [HttpPost]
        public async Task<ActionResult<NotaFiscal>> EmitirEImprimirNota([FromBody] NotaFiscal nota)
        {
            if (nota == null)
                return BadRequest("Dados da nota fiscal são obrigatórios.");

            if (string.IsNullOrWhiteSpace(nota.NumeroNota))
                return BadRequest("O número da nota fiscal é obrigatório.");

            if (nota.Itens == null || !nota.Itens.Any())
                return BadRequest("A nota fiscal precisa ter pelo menos um item.");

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
                            
                            await transaction.RollbackAsync();
                            return BadRequest($"Erro ao abater o estoque do produto ID {item.ProdutoId}: {erro}");
                        }
                    }
                    catch (HttpRequestException ex)
                    {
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

                await transaction.CommitAsync();

                return CreatedAtAction(nameof(GetNota), new { id = nota.Id }, nota);
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new 
                { 
                    Message = "Ocorreu um erro inesperado ao emitir a nota fiscal. A operação foi cancelada.",
                    Error = ex.Message
                });
            }
        }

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

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var oldItems = notaExistente.Itens.ToDictionary(i => i.ProdutoId);
                var newItems = nota.Itens.ToDictionary(i => i.ProdutoId);
                var stockAdjustments = new Dictionary<int, int>(); // Key: ProdutoId, Value: Quantidade a ajustar (+ para repor, - para abater)

                foreach (var oldItem in oldItems.Values)
                {
                    if (newItems.TryGetValue(oldItem.ProdutoId, out var newItem))
                    {
                        var difference = oldItem.Quantidade - newItem.Quantidade;
                        if (difference != 0)
                        {
                            stockAdjustments[oldItem.ProdutoId] = difference;
                        }
                        newItems.Remove(oldItem.ProdutoId); // Remove da lista de novos para sabermos quais sobraram (os realmente novos)
                    }
                    else
                    {
                        stockAdjustments[oldItem.ProdutoId] = oldItem.Quantidade;
                    }
                }

                foreach (var newItem in newItems.Values)
                {
                    stockAdjustments[newItem.ProdutoId] = -newItem.Quantidade;
                }

                foreach (var adjustment in stockAdjustments)
                {
                    var produtoId = adjustment.Key;
                    var quantidade = adjustment.Value;

                    if (quantidade == 0) continue;

                    var endpoint = quantidade > 0 ? $"/api/produtos/{produtoId}/repor-estoque" : $"/api/produtos/{produtoId}/abater-estoque";
                    var payload = Math.Abs(quantidade);

                    try
                    {
                        var response = await _httpClient.PostAsJsonAsync(endpoint, payload);
                        if (!response.IsSuccessStatusCode)
                        {
                            var erro = await response.Content.ReadAsStringAsync();
                            await transaction.RollbackAsync();
                            return BadRequest($"Erro ao ajustar o estoque do produto ID {produtoId}: {erro}");
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        await transaction.RollbackAsync();
                        return StatusCode(503, new { Message = "O Serviço de Estoque está indisponível. A nota não foi atualizada.", Error = ex.Message });
                    }
                }

                notaExistente.NumeroNota = nota.NumeroNota;
                notaExistente.DataEmissao = nota.DataEmissao;
                notaExistente.Status = nota.Status;

                _context.ItensNotaFiscal.RemoveRange(notaExistente.Itens);
                await _context.SaveChangesAsync(); // Aplica a remoção

                foreach (var item in nota.Itens)
                {
                    notaExistente.Itens.Add(new ItemNotaFiscal
                    {
                        ProdutoId = item.ProdutoId,
                        Quantidade = item.Quantidade
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "Ocorreu um erro inesperado ao atualizar a nota.", Error = ex.Message });
            }
            
            return NoContent();
        }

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

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteNota(int id)
        {
            var notaParaExcluir = await _context.NotasFiscais
                .Include(n => n.Itens)
                .FirstOrDefaultAsync(n => n.Id == id);
    
            if (notaParaExcluir == null)
                return NotFound();
    
            using var transaction = await _context.Database.BeginTransactionAsync();
    
            try
            {
                foreach (var item in notaParaExcluir.Itens)
                {
                    try
                    {
                        var response = await _httpClient.PostAsJsonAsync($"/api/produtos/{item.ProdutoId}/repor-estoque", item.Quantidade);
    
                        if (!response.IsSuccessStatusCode && response.StatusCode != System.Net.HttpStatusCode.NotFound)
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
    
                _context.NotasFiscais.Remove(notaParaExcluir);
                await _context.SaveChangesAsync();
    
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