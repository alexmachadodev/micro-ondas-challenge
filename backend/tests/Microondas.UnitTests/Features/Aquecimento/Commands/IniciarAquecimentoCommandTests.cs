namespace Microondas.UnitTests.Features.Aquecimento.Commands;

public class IniciarAquecimentoCommandTests
{
    private readonly IProgramaAquecimentoRepository _repository;
    private readonly IniciarAquecimentoCommandHandler _handler;

    public IniciarAquecimentoCommandTests()
    {
        _repository = Substitute.For<IProgramaAquecimentoRepository>();
        _handler = new IniciarAquecimentoCommandHandler(_repository);
    }

    [Fact]
    public async Task Handle_DeveIniciarManual_ComTempoPadrao_QuandoSemParametros()
    {
        // Arrange
        var command = new IniciarAquecimentoCommand(null, null, null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Contain("30s a potência 10");
        result.Should().Contain("Aquecimento iniciado");
    }

    [Fact]
    public async Task Handle_DeveIniciarManual_ComParametrosInformados()
    {
        // Arrange
        var command = new IniciarAquecimentoCommand(45, 8, null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Contain("45s a potência 8");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(121)]
    public async Task Handle_DeveLancarExcecao_QuandoTempoManualInvalido(int tempo)
    {
        // Arrange
        var command = new IniciarAquecimentoCommand(tempo, 10, null);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<MicroondasApplicationException>()
            .WithMessage("Tempo inválido (1s a 2min).");
    }

    [Fact]
    public async Task Handle_DeveIniciarComPrograma_QuandoProgramaExiste()
    {
        // Arrange
        var programa = new ProgramaAquecimento
        {
            Id = 1,
            Nome = "Teste",
            Tempo = 60,
            Potencia = 5,
            StringAquecimento = "*",
            Customizado = false
        };
        _repository.ObterPorId(1).Returns(programa);

        var command = new IniciarAquecimentoCommand(null, null, 1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Contain("Aquecimento iniciado com programa Teste");
        result.Should().Contain("60s a potência 5");
    }

    [Fact]
    public async Task Handle_DeveLancarExcecao_QuandoProgramaNaoEncontrado()
    {
        // Arrange
        _repository.ObterPorId(99).Returns((ProgramaAquecimento?)null);
        var command = new IniciarAquecimentoCommand(null, null, 99);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<MicroondasApplicationException>()
            .WithMessage("Programa não encontrado.");
    }
}
