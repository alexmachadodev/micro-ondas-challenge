namespace Microondas.UnitTests.Features.Programas.Commands;

public class CadastrarProgramaCommandTests
{
    private readonly IProgramaAquecimentoRepository _repository;
    private readonly CadastrarProgramaCommandHandler _handler;

    public CadastrarProgramaCommandTests()
    {
        _repository = Substitute.For<IProgramaAquecimentoRepository>();
        _handler = new CadastrarProgramaCommandHandler(_repository);
    }

    [Fact]
    public async Task Handle_DeveCadastrarPrograma_QuandoDadosValidos()
    {
        // Arrange
        var command = new CadastrarProgramaCommand("Nome", "Alimento", 30, 8, "!", "Instrucoes");

        _repository.Adicionar(Arg.Any<ProgramaAquecimento>())
            .Returns(call => call.Arg<ProgramaAquecimento>());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Nome.Should().Be("Nome");
        result.StringAquecimento.Should().Be("!");
        result.Customizado.Should().BeTrue();

        await _repository.Received(1).Adicionar(Arg.Is<ProgramaAquecimento>(p =>
            p.Nome == "Nome" &&
            p.StringAquecimento == "!" &&
            p.Customizado == true
        ));
    }
}
