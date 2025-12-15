namespace Microondas.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;

    public Usuario() { }

    public Usuario(string nomeUsuario, string senhaHash)
    {
        NomeUsuario = nomeUsuario;
        SenhaHash = senhaHash;
    }
}
