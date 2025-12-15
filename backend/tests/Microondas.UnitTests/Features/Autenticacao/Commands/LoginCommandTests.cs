namespace Microondas.UnitTests.Features.Autenticacao.Commands;

public class LoginCommandTests
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly LoginCommandHandler _handler;

    public LoginCommandTests()
    {
        _usuarioRepository = Substitute.For<IUsuarioRepository>();
        _tokenService = Substitute.For<ITokenService>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _handler = new LoginCommandHandler(_usuarioRepository, _tokenService, _passwordHasher);
    }

    [Fact]
    public async Task Handle_DeveRetornarToken_QuandoCredenciaisValidas()
    {
        // Arrange
        var command = new LoginCommand("admin", "admin");
        var usuario = new Usuario { NomeUsuario = "admin", SenhaHash = "hash" };

        _usuarioRepository.ObterPorNomeUsuario("admin").Returns(usuario);
        _passwordHasher.Verify("admin", "hash").Returns(true);
        _tokenService.GerarToken(usuario).Returns("token_valido");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be("token_valido");
        await _usuarioRepository.Received(1).ObterPorNomeUsuario("admin");
    }

    [Fact]
    public async Task Handle_DeveLancarExcecao_QuandoUsuarioNaoExiste()
    {
        // Arrange
        var command = new LoginCommand("user", "pass");
        _usuarioRepository.ObterPorNomeUsuario("user").Returns((Usuario?)null);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<MicroondasApplicationException>()
            .WithMessage("Usuário ou senha inválidos.");
    }

    [Fact]
    public async Task Handle_DeveLancarExcecao_QuandoSenhaInvalida()
    {
        // Arrange
        var command = new LoginCommand("admin", "wrongpass");
        var usuario = new Usuario { NomeUsuario = "admin", SenhaHash = "hash" };

        _usuarioRepository.ObterPorNomeUsuario("admin").Returns(usuario);
        _passwordHasher.Verify("wrongpass", "hash").Returns(false);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<MicroondasApplicationException>()
            .WithMessage("Usuário ou senha inválidos.");
    }
}
