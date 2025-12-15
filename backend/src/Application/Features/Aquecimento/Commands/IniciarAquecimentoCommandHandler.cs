namespace Microondas.Application.Features.Aquecimento.Commands;

public class IniciarAquecimentoCommandHandler(IProgramaAquecimentoRepository repository)
    : IRequestHandler<IniciarAquecimentoCommand, string>
{
    public async Task<string> Handle(IniciarAquecimentoCommand request, CancellationToken cancellationToken)
    {
        var tempoFinal = request.Tempo ?? 30;
        var potenciaFinal = request.Potencia ?? 10;
        var mensagem = "Aquecimento iniciado";

        if (request.ProgramaId.HasValue)
        {
            var programa = await repository.ObterPorId(request.ProgramaId.Value);
            if (programa is null) throw new MicroondasApplicationException("Programa não encontrado.");

            tempoFinal = programa.Tempo;
            potenciaFinal = programa.Potencia;
            mensagem = $"Aquecimento iniciado com programa {programa.Nome}";
        }
        else
        {
            if (tempoFinal is < 1 or > 120)
                throw new MicroondasApplicationException("Tempo inválido (1s a 2min).");
        }

        return $"{mensagem}: {tempoFinal}s a potência {potenciaFinal}.";
    }
}