using BillingAPI.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "billing.db");

static bool HasLegacyShadowForeignKey(string dbPath)
{
    if (!File.Exists(dbPath))
        return false;

    try
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA table_info('ItensNotaFiscal');";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var columnName = reader.GetString(1);
            if (string.Equals(columnName, "NotaFiscalId1", StringComparison.OrdinalIgnoreCase))
                return true;
        }
    }
    catch
    {
        return false;
    }

    return false;
}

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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BillingDbContext>();

    try
    {
        if (HasLegacyShadowForeignKey(dbPath))
        {
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }
        else
        {
            db.Database.Migrate();
        }
    }
    catch
    {
        if (File.Exists(dbPath))
        {
            db.Database.EnsureDeleted();
        }

        db.Database.EnsureCreated();
    }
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