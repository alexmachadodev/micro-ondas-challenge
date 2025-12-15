using Microondas.Application.Interfaces;

namespace Microondas.Application.Features.Autenticacao.Commands;

public class LoginCommandHandler(IUsuarioRepository usuarioRepository, ITokenService tokenService,
    IPasswordHasher passwordHasher) : IRequestHandler<LoginCommand, string>
{
    public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var usuario = await usuarioRepository.ObterPorNomeUsuario(request.NomeUsuario);

        if (usuario is null || passwordHasher.Verify(request.Senha, usuario.SenhaHash) is false)
            throw new MicroondasApplicationException("Usuário ou senha inválidos.");

        return tokenService.GerarToken(usuario);
    }
}