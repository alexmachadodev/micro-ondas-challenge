namespace Microondas.Application.Features.Aquecimento.Commands;

public record IniciarAquecimentoCommand(int? Tempo, int? Potencia, int? ProgramaId) : IRequest<string>;

public class IniciarAquecimentoCommandValidator : AbstractValidator<IniciarAquecimentoCommand>
{
    public IniciarAquecimentoCommandValidator()
    {
        RuleFor(x => x.Potencia)
            .InclusiveBetween(1, 10).When(x => x.Potencia.HasValue).WithMessage("Potência deve ser entre 1 e 10.");

        RuleFor(x => x.Tempo)
            .InclusiveBetween(1, 120).When(x => x.Tempo.HasValue && !x.ProgramaId.HasValue)
            .WithMessage("Tempo deve ser entre 1 e 120 segundos para aquecimento manual.");
    }
}