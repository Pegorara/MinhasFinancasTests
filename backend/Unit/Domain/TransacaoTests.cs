using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.Unit.Tests.Domain;

/// <summary>
/// Testes unitários para a entidade Transacao.
/// </summary>
public class TransacaoTests
{
    // ---------------------------------------------------------------
    // Propriedades públicas: Descricao, Valor, Tipo, Data
    // ---------------------------------------------------------------

    [Fact]
    public void Transacao_DeveTerValoresIniciais_QuandoCriada()
    {
        var transacao = new Transacao
        {
            Descricao = "Supermercado",
            Valor = 150.50m,
            Tipo = Transacao.ETipo.Despesa,
            Data = new DateTime(2024, 6, 1)
        };

        transacao.Descricao.Should().Be("Supermercado");
        transacao.Valor.Should().Be(150.50m);
        transacao.Tipo.Should().Be(Transacao.ETipo.Despesa);
        transacao.Data.Should().Be(new DateTime(2024, 6, 1));
    }

    [Fact]
    public void Transacao_IdDeveSerGerado_QuandoCriada()
    {
        var transacao = new Transacao { Descricao = "X", Valor = 10, Tipo = Transacao.ETipo.Despesa };

        transacao.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Transacao_DoisObjetos_DevemTerIdsDiferentes()
    {
        var t1 = new Transacao { Descricao = "A", Valor = 10, Tipo = Transacao.ETipo.Despesa };
        var t2 = new Transacao { Descricao = "B", Valor = 20, Tipo = Transacao.ETipo.Receita };

        t1.Id.Should().NotBe(t2.Id);
    }

    [Fact]
    public void Transacao_DataPadrao_DeveSerHoje()
    {
        var transacao = new Transacao { Descricao = "X", Valor = 10, Tipo = Transacao.ETipo.Despesa };

        transacao.Data.Should().Be(DateTime.Today);
    }

    [Theory]
    [InlineData(Transacao.ETipo.Despesa)]
    [InlineData(Transacao.ETipo.Receita)]
    public void Transacao_TipoDeveSerDefinivel(Transacao.ETipo tipo)
    {
        var transacao = new Transacao { Descricao = "X", Valor = 10, Tipo = tipo };

        transacao.Tipo.Should().Be(tipo);
    }

    // ---------------------------------------------------------------
    // PessoaId e CategoriaId iniciam como Guid.Empty (sem pessoa/categoria)
    // ---------------------------------------------------------------

    [Fact]
    public void Transacao_PessoaId_DeveSerVazio_QuandoCriadaSemPessoa()
    {
        var transacao = new Transacao { Descricao = "X", Valor = 10, Tipo = Transacao.ETipo.Despesa };

        transacao.PessoaId.Should().BeEmpty();
    }

    [Fact]
    public void Transacao_CategoriaId_DeveSerVazio_QuandoCriadaSemCategoria()
    {
        var transacao = new Transacao { Descricao = "X", Valor = 10, Tipo = Transacao.ETipo.Despesa };

        transacao.CategoriaId.Should().BeEmpty();
    }

    [Fact]
    public void Transacao_Pessoa_DeveSerNulo_QuandoCriadaSemPessoa()
    {
        var transacao = new Transacao { Descricao = "X", Valor = 10, Tipo = Transacao.ETipo.Despesa };

        transacao.Pessoa.Should().BeNull();
    }

    [Fact]
    public void Transacao_Categoria_DeveSerNulo_QuandoCriadaSemCategoria()
    {
        var transacao = new Transacao { Descricao = "X", Valor = 10, Tipo = Transacao.ETipo.Despesa };

        transacao.Categoria.Should().BeNull();
    }
}
