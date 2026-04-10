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

        // GET: api/notafiscal (Resolve o erro 404 ao abrir a tela no Angular)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotaFiscal>>> GetNotas()
        {
            return await _context.NotasFiscais.Include(n => n.Itens).ToListAsync();
        }

        // POST: api/notafiscal (Cria a nota e já se comunica com o estoque)
        [HttpPost]
        public async Task<ActionResult<NotaFiscal>> EmitirEImprimirNota(NotaFiscal nota)
        {
            nota.Status = StatusNota.Aberta; 

            // 1. Salva a nota no banco de Faturamento
            _context.NotasFiscais.Add(nota);
            await _context.SaveChangesAsync();

            // 2. Comunicação com o Microsserviço de Estoque
            foreach (var item in nota.Itens)
            {
                try
                {
                    // Tenta abater o estoque
                    var response = await _httpClient.PostAsJsonAsync($"/api/produtos/{item.ProdutoId}/abater-estoque", item.Quantidade);
                    
                    if (!response.IsSuccessStatusCode)
                    {
                        var erro = await response.Content.ReadAsStringAsync();
                        return BadRequest($"Erro no estoque do produto: {erro}");
                    }
                }
                catch (HttpRequestException)
                {
                    // REQUISITO OBRIGATÓRIO: Tratamento de Falhas
                    return StatusCode(503, "O Serviço de Estoque está temporariamente indisponível. Não foi possível imprimir a nota.");
                }
            }

            // 3. Se deu tudo certo no estoque, atualizamos o status da nota
            nota.Status = StatusNota.Fechada;
            await _context.SaveChangesAsync();

            return Ok(nota);
        }
    }
}