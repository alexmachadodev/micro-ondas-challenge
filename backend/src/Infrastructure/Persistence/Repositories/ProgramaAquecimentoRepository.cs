namespace Microondas.Infrastructure.Persistence.Repositories;

public class ProgramaAquecimentoRepository(MicroondasDbContext context) : IProgramaAquecimentoRepository
{
    public async Task<ProgramaAquecimento?> ObterPorId(int id)
        => await context.Programas.FindAsync(id);
    
    public async Task<List<ProgramaAquecimento>> ObterTodos()
        => await context.Programas.ToListAsync();
    
    public async Task<ProgramaAquecimento> Adicionar(ProgramaAquecimento programa)
    {
        context.Programas.Add(programa);
        await context.SaveChangesAsync();
        return programa;
    }

    public async Task<bool> ExisteStringAquecimento(string caracter)
        => await context.Programas.AnyAsync(p => p.StringAquecimento == caracter);
}
