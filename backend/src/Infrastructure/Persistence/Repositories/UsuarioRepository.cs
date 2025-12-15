namespace Microondas.Infrastructure.Persistence.Repositories;

public class UsuarioRepository(MicroondasDbContext context) : IUsuarioRepository
{
    public async Task<Usuario?> ObterPorNomeUsuario(string nomeUsuario)
        => await context.Usuarios.FirstOrDefaultAsync(u => u.NomeUsuario == nomeUsuario);

    public async Task<Usuario> Adicionar(Usuario usuario)
    {
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();
        return usuario;
    }
}
