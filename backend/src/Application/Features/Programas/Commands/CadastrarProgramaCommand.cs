namespace Microondas.Application.Features.Programas.Commands;

public record CadastrarProgramaCommand(string Nome, string Alimento, int Tempo, int Potencia, string StringAquecimento, string? Instrucoes) : IRequest<ProgramaAquecimento>;

public class CadastrarProgramaCommandValidator : AbstractValidator<CadastrarProgramaCommand>
{
    public CadastrarProgramaCommandValidator(IProgramaAquecimentoRepository repository)
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Nome é obrigatório.");
        RuleFor(x => x.Alimento).NotEmpty().WithMessage("Alimento é obrigatório.");
        RuleFor(x => x.Tempo).InclusiveBetween(1, 120).WithMessage("Tempo deve ser entre 1 e 120 segundos.");
        RuleFor(x => x.Potencia).InclusiveBetween(1, 10).WithMessage("Potência deve ser entre 1 e 10.");
        RuleFor(x => x.StringAquecimento)
            .NotEmpty().WithMessage("Caractere de aquecimento é obrigatório.")
            .Length(1).WithMessage("Caractere de aquecimento deve ter 1 caractere.")
            .Must(c => c != ".").WithMessage("Caractere '.' não é permitido.")
            .MustAsync(async (c, _) => await repository.ExisteStringAquecimento(c) is false).WithMessage("Caractere já em uso.");
    }
}
