using InventoryAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Adiciona o suporte aos nossos Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Configura o Banco de Dados
// Forma correta para SQLite
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlite("Data Source=inventory.db"));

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