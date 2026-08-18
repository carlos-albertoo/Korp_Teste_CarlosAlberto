using BillingAPI.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "billing.db");

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

// CONFIGURAÇÃO DO BANCO PARA SQLITE
// Usa o caminho absoluto do projeto para manter os dados persistidos corretamente
builder.Services.AddDbContext<BillingDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// CONFIGURAÇÃO DE CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:4201")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Garante que o banco de dados seja criado e as migrações aplicadas ao iniciar.
// O código anterior que apagava o banco de dados foi removido para garantir a persistência dos dados.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
    // O método Migrate() aplica migrações pendentes ao banco de dados e o criará se ele não existir.
    // Isso preserva os dados entre as reinicializações da aplicação.
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ATIVANDO O CORS
app.UseCors("PermitirAngular");

app.UseAuthorization();
app.MapControllers();

app.Run();