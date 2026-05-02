using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using MinhasFinancas.Domain.ValueObjects;
using Moq;
using Xunit;

namespace MinhasFinancas.Unit.Tests.Services;

/// <summary>
/// Testes unitários para PessoaService.
/// Usa Moq para isolar dependências de repositório.
/// </summary>
public class PessoaServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IPessoaRepository> _pessoaRepoMock;
    private readonly PessoaService _service;

    public PessoaServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _pessoaRepoMock = new Mock<IPessoaRepository>();
        _uowMock.Setup(u => u.Pessoas).Returns(_pessoaRepoMock.Object);
        _service = new PessoaService(_uowMock.Object);
    }

    // ---------------------------------------------------------------
    // GetByIdAsync
    // ---------------------------------------------------------------

    [Fact]
    public async Task GetByIdAsync_DeveRetornarDto_QuandoPessoaExiste()
    {
        var pessoa = new Pessoa
        {
            Nome = "Maria",
            DataNascimento = new DateTime(1990, 5, 10)
        };
        _pessoaRepoMock.Setup(r => r.GetByIdAsync(pessoa.Id)).ReturnsAsync(pessoa);

        var resultado = await _service.GetByIdAsync(pessoa.Id);

        resultado.Should().NotBeNull();
        resultado!.Nome.Should().Be("Maria");
        resultado.Id.Should().Be(pessoa.Id);
    }

    [Fact]
    public async Task GetByIdAsync_DeveRetornarNull_QuandoPessoaNaoExiste()
    {
        _pessoaRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Pessoa?)null);

        var resultado = await _service.GetByIdAsync(Guid.NewGuid());

        resultado.Should().BeNull();
    }

    // ---------------------------------------------------------------
    // CreateAsync
    // ---------------------------------------------------------------

    [Fact]
    public async Task CreateAsync_DeveSalvarPessoa_QuandoDadosValidos()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "João",
            DataNascimento = new DateTime(1995, 3, 20)
        };
        _pessoaRepoMock.Setup(r => r.AddAsync(It.IsAny<Pessoa>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var resultado = await _service.CreateAsync(dto);

        resultado.Nome.Should().Be("João");
        _pessoaRepoMock.Verify(r => r.AddAsync(It.IsAny<Pessoa>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DeveLancarArgumentNullException_QuandoDtoEhNulo()
    {
        var act = async () => await _service.CreateAsync(null!);

        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    // ---------------------------------------------------------------
    // UpdateAsync
    // ---------------------------------------------------------------

    [Fact]
    public async Task UpdateAsync_DeveAtualizar_QuandoPessoaExiste()
    {
        var pessoa = new Pessoa { Nome = "Carlos", DataNascimento = new DateTime(1985, 1, 1) };
        _pessoaRepoMock.Setup(r => r.GetByIdAsync(pessoa.Id)).ReturnsAsync(pessoa);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new UpdatePessoaDto { Nome = "Carlos Novo", DataNascimento = new DateTime(1985, 1, 1) };
        await _service.UpdateAsync(pessoa.Id, dto);

        pessoa.Nome.Should().Be("Carlos Novo");
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DeveLancarKeyNotFoundException_QuandoPessoaNaoExiste()
    {
        _pessoaRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Pessoa?)null);

        var dto = new UpdatePessoaDto { Nome = "Ninguém", DataNascimento = DateTime.Today.AddYears(-20) };
        var act = async () => await _service.UpdateAsync(Guid.NewGuid(), dto);

        await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("*Pessoa não encontrada*");
    }

    // ---------------------------------------------------------------
    // DeleteAsync
    // ---------------------------------------------------------------

    [Fact]
    public async Task DeleteAsync_DeveChamarDelete_EDarSaveChanges()
    {
        var id = Guid.NewGuid();
        _pessoaRepoMock.Setup(r => r.DeleteAsync(id)).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        await _service.DeleteAsync(id);

        _pessoaRepoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
