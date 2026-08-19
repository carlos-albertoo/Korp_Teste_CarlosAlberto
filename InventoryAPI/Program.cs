using InventoryAPI.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "inventory.db");

// 1. Adiciona o suporte aos nossos Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Configura o Banco de Dados
// Usa o caminho absoluto do projeto para não criar um banco novo ao iniciar de outro diretório
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// ==========================================
// 3. CONFIGURAÇÃO DE CORS (Liberando o Angular)
// ==========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // URL do seu Frontend
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Garante que o banco de dados seja criado e as migrações aplicadas ao iniciar.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ==========================================
// 4. ATIVANDO O CORS (Deve vir antes do Authorization e MapControllers)
// ==========================================
app.UseCors("PermitirAngular");

app.UseAuthorization();
app.MapControllers();

app.Run();