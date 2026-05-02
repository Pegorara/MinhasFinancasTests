using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using Moq;
using Xunit;

namespace MinhasFinancas.Unit.Tests.Services;

/// <summary>
/// Testes unitários para TransacaoService.
/// </summary>
public class TransacaoServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepoMock;
    private readonly Mock<IPessoaRepository> _pessoaRepoMock;
    private readonly Mock<ITransacaoRepository> _transacaoRepoMock;
    private readonly TransacaoService _service;

    public TransacaoServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _categoriaRepoMock = new Mock<ICategoriaRepository>();
        _pessoaRepoMock = new Mock<IPessoaRepository>();
        _transacaoRepoMock = new Mock<ITransacaoRepository>();

        _uowMock.Setup(u => u.Categorias).Returns(_categoriaRepoMock.Object);
        _uowMock.Setup(u => u.Pessoas).Returns(_pessoaRepoMock.Object);
        _uowMock.Setup(u => u.Transacoes).Returns(_transacaoRepoMock.Object);

        _service = new TransacaoService(_uowMock.Object);
    }

    [Fact]
    public async Task CreateAsync_DeveLancarArgumentException_QuandoCategoriaInexistente()
    {
        _categoriaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Categoria?)null);

        _pessoaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(new Pessoa { Nome = "Maria", DataNascimento = DateTime.Today.AddYears(-25) });

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = Guid.NewGuid(),
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Today
        };

        var act = async () => await _service.CreateAsync(dto);

        await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*Categoria*");
    }

    [Fact]
    public async Task CreateAsync_DeveLancarArgumentException_QuandoPessoaInexistente()
    {
        _categoriaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(new Categoria { Descricao = "Alimentação", Finalidade = Categoria.EFinalidade.Despesa });

        _pessoaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Pessoa?)null);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = Guid.NewGuid(),
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Today
        };

        var act = async () => await _service.CreateAsync(dto);

        await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*Pessoa*");
    }

    // ---------------------------------------------------------------
    // CreateAsync — ordem de validação Categoria vs Pessoa
    // ---------------------------------------------------------------

    [Fact]
    public async Task CreateAsync_DeveValidarCategoria_AntesDePessoa()
    {
        // Ambos inexistentes — mas categoria é checada primeiro no service
        _categoriaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Categoria?)null);

        _pessoaRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Pessoa?)null);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = Guid.NewGuid(),
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Today
        };

        var act = async () => await _service.CreateAsync(dto);

        // Deve lançar erro de Categoria (não de Pessoa), pois categoria é validada primeiro
        await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*Categoria*");
    }

    [Fact]
    public async Task GetByIdAsync_DeveRetornarNull_QuandoTransacaoNaoExiste()
    {
        _transacaoRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Transacao?)null);

        var resultado = await _service.GetByIdAsync(Guid.NewGuid());

        resultado.Should().BeNull();
    }

    // ---------------------------------------------------------------
    // BUG-002: TransacaoService não expõe UpdateAsync nem DeleteAsync
    // ---------------------------------------------------------------

    [Fact]
    public void TransacaoService_NaoDeveImplementar_UpdateAsync()
    {
        // Verifica via reflexão que o método não existe na interface ITransacaoService
        var tipo = typeof(ITransacaoService);
        var metodo = tipo.GetMethod("UpdateAsync");

        // BUG-002: esperamos que UPDATE exista, mas ele não existe.
        // Este teste DOCUMENTA o bug — vai passar enquanto o bug existir.
        metodo.Should().BeNull("BUG-002: ITransacaoService não possui UpdateAsync — transações não podem ser editadas.");
    }

    [Fact]
    public void TransacaoService_NaoDeveImplementar_DeleteAsync()
    {
        var tipo = typeof(ITransacaoService);
        var metodo = tipo.GetMethod("DeleteAsync");

        // BUG-002: esperamos que DELETE exista, mas ele não existe.
        metodo.Should().BeNull("BUG-002: ITransacaoService não possui DeleteAsync — transações não podem ser removidas individualmente.");
    }
}

