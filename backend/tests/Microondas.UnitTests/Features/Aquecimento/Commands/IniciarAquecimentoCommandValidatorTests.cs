
namespace Microondas.UnitTests.Features.Aquecimento.Commands;

public class IniciarAquecimentoCommandValidatorTests
{
    private readonly IniciarAquecimentoCommandValidator _validator = new();

    [Fact]
    public void Deve_Ter_Erro_Quando_Potencia_Invalida()
    {
        var model = new IniciarAquecimentoCommand(30, 11, null);
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Potencia);
    }

    [Fact]
    public void Deve_Ter_Erro_Quando_Tempo_Manual_Invalido()
    {
        var model = new IniciarAquecimentoCommand(121, 8, null); // Sem ProgramaId
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Tempo);
    }

    [Fact]
    public void Nao_Deve_Ter_Erro_Quando_Tempo_Excede_Limite_Mas_E_Programa()
    {
        var model = new IniciarAquecimentoCommand(150, 8, 1); 
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(x => x.Tempo);
    }
}
