using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Integration.Tests.Fixtures;
using Xunit;

namespace MinhasFinancas.Integration.Tests.Controllers;

/// <summary>
/// Testes de integração para /api/v1.0/categorias.
/// </summary>
public class CategoriasControllerTests : IClassFixture<MinhasFinancasWebFactory>
{
    private readonly HttpClient _client;

    public CategoriasControllerTests(MinhasFinancasWebFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_DeveRetornar200()
    {
        var response = await _client.GetAsync("/api/v1.0/categorias");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_DeveRetornar201_ComCategoriaDespesa()
    {
        var dto = new CreateCategoriaDto
        {
            Descricao = "Moradia",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/categorias", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var categoria = await response.Content.ReadFromJsonAsync<CategoriaDto>();
        categoria!.Finalidade.Should().Be(Categoria.EFinalidade.Despesa);
    }

    [Fact]
    public async Task Create_DeveRetornar201_ComCategoriaReceita()
    {
        var dto = new CreateCategoriaDto
        {
            Descricao = "Investimentos",
            Finalidade = Categoria.EFinalidade.Receita
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/categorias", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var categoria = await response.Content.ReadFromJsonAsync<CategoriaDto>();
        categoria!.Finalidade.Should().Be(Categoria.EFinalidade.Receita);
    }

    [Fact]
    public async Task Create_DeveRetornar201_ComCategoriaAmbas()
    {
        var dto = new CreateCategoriaDto
        {
            Descricao = "Transferência",
            Finalidade = Categoria.EFinalidade.Ambas
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/categorias", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoDescricaoVazia()
    {
        var dto = new CreateCategoriaDto
        {
            Descricao = "",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/categorias", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetById_DeveRetornar404_QuandoCategoriaNaoExiste()
    {
        var response = await _client.GetAsync($"/api/v1.0/categorias/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
