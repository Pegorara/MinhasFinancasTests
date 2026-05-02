using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.Unit.Tests.Domain;

/// <summary>
/// Testes unitários para a entidade Pessoa.
/// Foco: cálculo de idade e regra de maioridade.
/// </summary>
public class PessoaTests
{
    // ---------------------------------------------------------------
    // Cálculo de idade
    // ---------------------------------------------------------------

    [Fact]
    public void Idade_DeveRetornarIdadeCorreta_QuandoAniversarioJaPassouEsteAno()
    {
        var hoje = DateTime.Today;
        var nascimento = hoje.AddYears(-25).AddDays(-1); // fez 25 anos ontem
        var pessoa = new Pessoa { DataNascimento = nascimento };

        pessoa.Idade.Should().Be(25);
    }

    [Fact]
    public void Idade_DeveRetornarIdadeCorreta_QuandoAniversarioAindaNaoPassouEsteAno()
    {
        var hoje = DateTime.Today;
        var nascimento = hoje.AddYears(-25).AddDays(1); // faz 25 anos amanhã
        var pessoa = new Pessoa { DataNascimento = nascimento };

        pessoa.Idade.Should().Be(24);
    }

    [Fact]
    public void Idade_DeveRetornarZero_QuandoNasceuHoje()
    {
        var pessoa = new Pessoa { DataNascimento = DateTime.Today };

        pessoa.Idade.Should().Be(0);
    }

    // ---------------------------------------------------------------
    // Regra: EhMaiorDeIdade
    // ---------------------------------------------------------------

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarTrue_QuandoPessoaTem18Anos()
    {
        var pessoa = new Pessoa { DataNascimento = DateTime.Today.AddYears(-18) };

        pessoa.EhMaiorDeIdade().Should().BeTrue();
    }

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarTrue_QuandoPessoaTemMaisDe18Anos()
    {
        var pessoa = new Pessoa { DataNascimento = DateTime.Today.AddYears(-30) };

        pessoa.EhMaiorDeIdade().Should().BeTrue();
    }

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarFalse_QuandoPessoaTem17Anos()
    {
        // Nasceu há exatamente 17 anos e 364 dias (ainda não fez 18)
        var nascimento = DateTime.Today.AddYears(-18).AddDays(1);
        var pessoa = new Pessoa { DataNascimento = nascimento };

        pessoa.EhMaiorDeIdade().Should().BeFalse();
    }

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarFalse_QuandoPessoaTemMenosDe18Anos()
    {
        var pessoa = new Pessoa { DataNascimento = DateTime.Today.AddYears(-10) };

        pessoa.EhMaiorDeIdade().Should().BeFalse();
    }
}
