namespace Microondas.Application.Features.Programas.Queries;

public class ListarProgramasQueryHandler(IProgramaAquecimentoRepository repository)
    : IRequestHandler<ListarProgramasQuery, List<ProgramaAquecimento>>
{
    public async Task<List<ProgramaAquecimento>> Handle(ListarProgramasQuery request, CancellationToken cancellationToken)
        => await repository.ObterTodos();
}