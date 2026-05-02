using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinhasFinancas.API.Controllers;
using MinhasFinancas.Infrastructure.Data;

namespace MinhasFinancas.Integration.Tests.Fixtures;

public class MinhasFinancasWebFactory : WebApplicationFactory<PessoasController>
{
    private readonly string _dbName = $"TestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove TODOS os registros relacionados ao EF Core para evitar
            // conflito entre SQLite (registrado pela aplicação) e InMemory
            var toRemove = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<MinhasFinancasDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions) ||
                    (d.ServiceType.FullName != null &&
                    d.ServiceType.FullName.Contains("EntityFrameworkCore")))
                .ToList();

            foreach (var descriptor in toRemove)
                services.Remove(descriptor);

            // Adiciona InMemory isolado por teste
            services.AddDbContext<MinhasFinancasDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });

            // Garante que o schema do banco está criado
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<MinhasFinancasDbContext>();
            db.Database.EnsureCreated();
        });
    }
}
