namespace Microondas.Domain.Interfaces;

public interface IProgramaAquecimentoRepository
{
    Task<ProgramaAquecimento?> ObterPorId(int id);
    Task<List<ProgramaAquecimento>> ObterTodos();
    Task<ProgramaAquecimento> Adicionar(ProgramaAquecimento programa);
    Task<bool> ExisteStringAquecimento(string caracter);
}
