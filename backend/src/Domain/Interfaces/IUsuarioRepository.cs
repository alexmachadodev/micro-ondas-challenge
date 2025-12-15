namespace Microondas.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorNomeUsuario(string nomeUsuario);
    Task<Usuario> Adicionar(Usuario usuario);
}
