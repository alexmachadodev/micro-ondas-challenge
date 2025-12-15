namespace Microondas.Application.Features.Programas.Commands;

public class CadastrarProgramaCommandHandler(IProgramaAquecimentoRepository repository)
    : IRequestHandler<CadastrarProgramaCommand, ProgramaAquecimento>
{
    public async Task<ProgramaAquecimento> Handle(CadastrarProgramaCommand request, CancellationToken cancellationToken)
    {
        var programa = new ProgramaAquecimento(
            request.Nome,
            request.Alimento,
            request.Tempo,
            request.Potencia,
            request.StringAquecimento,
            request.Instrucoes,
            true
        );

        return await repository.Adicionar(programa);
    }
}