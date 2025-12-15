namespace Microondas.UnitTests.Features.Programas.Commands;

public class CadastrarProgramaCommandValidatorTests
{
    private readonly CadastrarProgramaCommandValidator _validator;
    private readonly IProgramaAquecimentoRepository _repository;

    public CadastrarProgramaCommandValidatorTests()
    {
        _repository = Substitute.For<IProgramaAquecimentoRepository>();
        _validator = new CadastrarProgramaCommandValidator(_repository);
    }

    [Fact]
    public async Task Deve_Ter_Erro_Quando_Nome_Vazio()
    {
        var model = new CadastrarProgramaCommand("", "Alimento", 30, 8, "!", "Instrucoes");
        var result = await _validator.TestValidateAsync(model);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public async Task Deve_Ter_Erro_Quando_Tempo_Fora_Do_Range()
    {
        var model = new CadastrarProgramaCommand("Nome", "Alimento", 0, 8, "!", "Instrucoes");
        var result = await _validator.TestValidateAsync(model);
        result.ShouldHaveValidationErrorFor(x => x.Tempo);
        
        var model2 = new CadastrarProgramaCommand("Nome", "Alimento", 121, 8, "!", "Instrucoes");
        var result2 = await _validator.TestValidateAsync(model2);
        result2.ShouldHaveValidationErrorFor(x => x.Tempo);
    }

    [Fact]
    public async Task Deve_Ter_Erro_Quando_Potencia_Fora_Do_Range()
    {
        var model = new CadastrarProgramaCommand("Nome", "Alimento", 30, 11, "!", "Instrucoes");
        var result = await _validator.TestValidateAsync(model);
        result.ShouldHaveValidationErrorFor(x => x.Potencia);
    }

    [Fact]
    public async Task Deve_Ter_Erro_Quando_Caractere_Invalido()
    {
        var model = new CadastrarProgramaCommand("Nome", "Alimento", 30, 8, ".", "Instrucoes");
        var result = await _validator.TestValidateAsync(model);
        result.ShouldHaveValidationErrorFor(x => x.StringAquecimento)
              .WithErrorMessage("Caractere '.' não é permitido.");
    }

    [Fact]
    public async Task Deve_Ter_Erro_Quando_Caractere_Duplicado()
    {
        _repository.ExisteStringAquecimento("!").Returns(true);
        var model = new CadastrarProgramaCommand("Nome", "Alimento", 30, 8, "!", "Instrucoes");
        var result = await _validator.TestValidateAsync(model);
        result.ShouldHaveValidationErrorFor(x => x.StringAquecimento)
              .WithErrorMessage("Caractere já em uso.");
    }
}
