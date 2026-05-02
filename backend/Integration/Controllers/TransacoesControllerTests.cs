using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Integration.Tests.Fixtures;
using Xunit;

namespace MinhasFinancas.Integration.Tests.Controllers;

/// <summary>
/// Testes de integração para /api/v1.0/transacoes.
/// Valida as regras de negócio através da API HTTP completa.
/// </summary>
public class TransacoesControllerTests : IClassFixture<MinhasFinancasWebFactory>
{
    private readonly HttpClient _client;

    public TransacoesControllerTests(MinhasFinancasWebFactory factory)
    {
        _client = factory.CreateClient();
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------

    private async Task<PessoaDto> CriarPessoa(string nome, DateTime nascimento)
    {
        var resp = await _client.PostAsJsonAsync("/api/v1.0/pessoas",
            new CreatePessoaDto { Nome = nome, DataNascimento = nascimento });
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<PessoaDto>())!;
    }

    private async Task<CategoriaDto> CriarCategoria(string descricao, Categoria.EFinalidade finalidade)
    {
        var resp = await _client.PostAsJsonAsync("/api/v1.0/categorias",
            new CreateCategoriaDto { Descricao = descricao, Finalidade = finalidade });
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<CategoriaDto>())!;
    }

    // ---------------------------------------------------------------
    // POST /transacoes — happy path
    // ---------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar201_QuandoDespesaValida()
    {
        var pessoa = await CriarPessoa("Adulto Despesa", DateTime.Today.AddYears(-30));
        var categoria = await CriarCategoria("Alimentação", Categoria.EFinalidade.Despesa);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Supermercado",
            Valor = 200,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/transacoes", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_DeveRetornar201_QuandoReceitaComMaiorDeIdade()
    {
        var pessoa = await CriarPessoa("Adulto Receita", DateTime.Today.AddYears(-25));
        var categoria = await CriarCategoria("Salário", Categoria.EFinalidade.Receita);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Salário mensal",
            Valor = 3000,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/transacoes", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_DeveRetornar201_QuandoDespesaComMenorDeIdade()
    {
        var pessoa = await CriarPessoa("Menor Despesa", DateTime.Today.AddYears(-15));
        var categoria = await CriarCategoria("Lanche", Categoria.EFinalidade.Despesa);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Lanche na escola",
            Valor = 10,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/transacoes", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    // ---------------------------------------------------------------
    // POST /transacoes — regras de negócio violadas (BUG-001)
    // ---------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar400_QuandoMenorDeIdadeRegistraReceita()
    {
        var pessoa = await CriarPessoa("Menor Receita", DateTime.Today.AddYears(-14));
        var categoria = await CriarCategoria("Renda Menor", Categoria.EFinalidade.Receita);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Receita proibida",
            Valor = 500,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/transacoes", dto);

        // BUG-001: O controller captura ArgumentException mas a regra lança
        // InvalidOperationException — o middleware retorna 500.
        // Esperamos 400 (Bad Request), mas o sistema retorna 500.
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoCategoriaIncompativelComTipo()
    {
        var pessoa = await CriarPessoa("Adulto Categoria Errada", DateTime.Today.AddYears(-30));
        var categoriaReceita = await CriarCategoria("Categoria Receita", Categoria.EFinalidade.Receita);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Despesa com categoria errada",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa, // tipo Despesa com categoria Receita
            CategoriaId = categoriaReceita.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/transacoes", dto);

        // BUG-001: Mesma situação — InvalidOperationException não é capturada → 500
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ---------------------------------------------------------------
    // POST /transacoes — entidades inexistentes
    // ---------------------------------------------------------------

    [Fact]
    public async Task Create_DeveRetornar400_QuandoCategoriaInexistente()
    {
        var pessoa = await CriarPessoa("Adulto Cat Inexistente", DateTime.Today.AddYears(-25));

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = Guid.NewGuid(), // não existe
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/transacoes", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_DeveRetornar400_QuandoPessoaInexistente()
    {
        var categoria = await CriarCategoria("Categoria Válida", Categoria.EFinalidade.Despesa);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = Guid.NewGuid(), // não existe
            Data = DateTime.Today
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/transacoes", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ---------------------------------------------------------------
    // Exclusão em cascata (BUG-004)
    // ---------------------------------------------------------------

    [Fact]
    public async Task DeletePessoa_DeveRemoverTransacoesAssociadas()
    {
        var pessoa = await CriarPessoa("Pessoa Com Transacoes", DateTime.Today.AddYears(-25));
        var categoria = await CriarCategoria("Categoria Cascata", Categoria.EFinalidade.Despesa);

        // Cria transação vinculada
        var createDto = new CreateTransacaoDto
        {
            Descricao = "Transação para cascata",
            Valor = 50,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Today
        };
        var transacaoResp = await _client.PostAsJsonAsync("/api/v1.0/transacoes", createDto);
        transacaoResp.EnsureSuccessStatusCode();
        var transacao = await transacaoResp.Content.ReadFromJsonAsync<TransacaoDto>();

        // Deleta a pessoa
        var deleteResp = await _client.DeleteAsync($"/api/v1.0/pessoas/{pessoa.Id}");
        deleteResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // A transação deve ter sido removida em cascata (BUG-004: pode não acontecer)
        var transacaoGetResp = await _client.GetAsync($"/api/v1.0/transacoes/{transacao!.Id}");
        transacaoGetResp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
