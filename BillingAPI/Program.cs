using BillingAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

// CONFIGURAÇÃO DO BANCO PARA SQLITE
builder.Services.AddDbContext<BillingDbContext>(options =>
    options.UseSqlite("Data Source=billing.db"));

// CONFIGURAÇÃO DE CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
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

// ATIVANDO O CORS
app.UseCors("PermitirAngular");

app.UseAuthorization();
app.MapControllers();

app.Run();