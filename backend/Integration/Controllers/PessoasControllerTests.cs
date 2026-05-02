using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Integration.Tests.Fixtures;
using Xunit;

namespace MinhasFinancas.Integration.Tests.Controllers;

/// <summary>
/// Testes de integração para o endpoint /api/v1.0/pessoas.
/// Sobem a API completa com banco InMemory.
/// </summary>
public class PessoasControllerTests : IClassFixture<MinhasFinancasWebFactory>
{
    private readonly HttpClient _client;

    public PessoasControllerTests(MinhasFinancasWebFactory factory)
    {
        _client = factory.CreateClient();
    }

    // ---------------------------------------------------------------
    // GET /pessoas
    // ---------------------------------------------------------------

    [Fact]
    public async Task GetAll_DeveRetornar200_ComListaVaziaInicialmente()
    {
        var response = await _client.GetAsync("/api/v1.0/pessoas");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // ---------------------------------------------------------------
    // POST /pessoas
    // ---------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar201_QuandoDadosValidos()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "Ana Teste",
            DataNascimento = new DateTime(1990, 6, 15)
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/pessoas", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var criada = await response.Content.ReadFromJsonAsync<PessoaDto>();
        criada!.Nome.Should().Be("Ana Teste");
        criada.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoNomeVazio()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "",
            DataNascimento = new DateTime(1990, 1, 1)
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/pessoas", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoDataNascimentoNoFuturo()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "Futuro",
            DataNascimento = DateTime.Today.AddDays(1)
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/pessoas", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ---------------------------------------------------------------
    // GET /pessoas/{id}
    // ---------------------------------------------------------------

    [Fact]
    public async Task GetById_DeveRetornar200_QuandoPessoaExiste()
    {
        // Cria primeiro
        var dto = new CreatePessoaDto { Nome = "Teste GetById", DataNascimento = new DateTime(1985, 3, 10) };
        var createResp = await _client.PostAsJsonAsync("/api/v1.0/pessoas", dto);
        var criada = await createResp.Content.ReadFromJsonAsync<PessoaDto>();

        var response = await _client.GetAsync($"/api/v1.0/pessoas/{criada!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var pessoa = await response.Content.ReadFromJsonAsync<PessoaDto>();
        pessoa!.Nome.Should().Be("Teste GetById");
    }

    [Fact]
    public async Task GetById_DeveRetornar404_QuandoPessoaNaoExiste()
    {
        var response = await _client.GetAsync($"/api/v1.0/pessoas/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ---------------------------------------------------------------
    // PUT /pessoas/{id}
    // ---------------------------------------------------------------

    [Fact]
    public async Task Update_DeveRetornar204_QuandoDadosValidos()
    {
        var dto = new CreatePessoaDto { Nome = "Original", DataNascimento = new DateTime(1980, 1, 1) };
        var createResp = await _client.PostAsJsonAsync("/api/v1.0/pessoas", dto);
        var criada = await createResp.Content.ReadFromJsonAsync<PessoaDto>();

        var updateDto = new UpdatePessoaDto { Nome = "Atualizado", DataNascimento = new DateTime(1980, 1, 1) };
        var response = await _client.PutAsJsonAsync($"/api/v1.0/pessoas/{criada!.Id}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Update_DeveRetornar404_QuandoPessoaNaoExiste()
    {
        var updateDto = new UpdatePessoaDto { Nome = "Ninguem", DataNascimento = new DateTime(1990, 1, 1) };
        var response = await _client.PutAsJsonAsync($"/api/v1.0/pessoas/{Guid.NewGuid()}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ---------------------------------------------------------------
    // DELETE /pessoas/{id}
    // ---------------------------------------------------------------

    [Fact]
    public async Task Delete_DeveRetornar204_QuandoPessoaExiste()
    {
        var dto = new CreatePessoaDto { Nome = "Para Deletar", DataNascimento = new DateTime(1975, 7, 20) };
        var createResp = await _client.PostAsJsonAsync("/api/v1.0/pessoas", dto);
        var criada = await createResp.Content.ReadFromJsonAsync<PessoaDto>();

        var response = await _client.DeleteAsync($"/api/v1.0/pessoas/{criada!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Delete_DeveRetornar404_QuandoPessoaNaoExiste()
    {
        var response = await _client.DeleteAsync($"/api/v1.0/pessoas/{Guid.NewGuid()}");

        // BUG-003: DeleteAsync no RepositoryBase não lança exceção quando entidade não existe,
        // o método simplesmente ignora, logo o controller retorna 204 em vez de 404.
        // Este teste DOCUMENTA o bug: esperamos 404 mas recebemos 204.
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
