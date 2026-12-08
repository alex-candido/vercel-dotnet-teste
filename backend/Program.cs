using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddDbContext<AppDb>(options => options.UseNpgsql(Database.ConnectionString()));

var app = builder.Build();
var uptime = Stopwatch.StartNew();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDb>().Database.Migrate();
}

app.MapGet("/api/status", () => new
{
    app = "vercel-dotnet-teste",
    dotnet = RuntimeInformation.FrameworkDescription,
    upSeconds = (int)uptime.Elapsed.TotalSeconds,
});

app.MapGet("/api/hello", (string? nome) => new { mensagem = $"Olá, {nome ?? "mundo"}!" });

app.MapPost("/api/visitas", async (AppDb db) =>
{
    var visit = new Visit { VisitedAt = DateTime.UtcNow };
    db.Visits.Add(visit);
    await db.SaveChangesAsync();
    return new { visita = visit.Id, total = await db.Visits.CountAsync() };
});

app.Run();

public class Visit
{
    public long Id { get; set; }
    public DateTime VisitedAt { get; set; }
}

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<Visit> Visits => Set<Visit>();

    protected override void OnModelCreating(ModelBuilder model) =>
        model.Entity<Visit>().ToTable("dotnet_visits");
}

static class Database
{
    public static string ConnectionString()
    {
        string Env(string name, string fallback) => Environment.GetEnvironmentVariable(name) ?? fallback;

        return new NpgsqlConnectionStringBuilder
        {
            Host = Environment.GetEnvironmentVariable("PGHOST_UNPOOLED") ?? Env("PGHOST", "localhost"),
            Database = Env("PGDATABASE", "teste"),
            Username = Env("PGUSER", "teste"),
            Password = Env("PGPASSWORD", "teste"),
            SslMode = Enum.Parse<SslMode>(Env("PGSSLMODE", "Require"), ignoreCase: true),
            MaxPoolSize = 3,
        }.ConnectionString;
    }
}
