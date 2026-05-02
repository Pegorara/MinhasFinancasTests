using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.Unit.Tests.Domain;

/// <summary>
/// Testes unitários para a entidade Categoria.
/// Foco: regra de compatibilidade de tipo (PermiteTipo).
/// </summary>
public class CategoriaTests
{
    // ---------------------------------------------------------------
    // Categoria de Despesa
    // ---------------------------------------------------------------

    [Fact]
    public void PermiteTipo_DeveRetornarTrue_QuandoCategoriaEhDespesaETipoEhDespesa()
    {
        var categoria = new Categoria { Finalidade = Categoria.EFinalidade.Despesa };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeTrue();
    }

    [Fact]
    public void PermiteTipo_DeveRetornarFalse_QuandoCategoriaEhDespesaETipoEhReceita()
    {
        var categoria = new Categoria { Finalidade = Categoria.EFinalidade.Despesa };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeFalse();
    }

    // ---------------------------------------------------------------
    // Categoria de Receita
    // ---------------------------------------------------------------

    [Fact]
    public void PermiteTipo_DeveRetornarTrue_QuandoCategoriaEhReceitaETipoEhReceita()
    {
        var categoria = new Categoria { Finalidade = Categoria.EFinalidade.Receita };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeTrue();
    }

    [Fact]
    public void PermiteTipo_DeveRetornarFalse_QuandoCategoriaEhReceitaETipoEhDespesa()
    {
        var categoria = new Categoria { Finalidade = Categoria.EFinalidade.Receita };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeFalse();
    }

    // ---------------------------------------------------------------
    // Categoria Ambas
    // ---------------------------------------------------------------

    [Fact]
    public void PermiteTipo_DeveRetornarTrue_QuandoCategoriaEhAmbasETipoEhDespesa()
    {
        var categoria = new Categoria { Finalidade = Categoria.EFinalidade.Ambas };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeTrue();
    }

    [Fact]
    public void PermiteTipo_DeveRetornarTrue_QuandoCategoriaEhAmbasETipoEhReceita()
    {
        var categoria = new Categoria { Finalidade = Categoria.EFinalidade.Ambas };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeTrue();
    }
}
