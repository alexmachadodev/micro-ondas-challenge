namespace Microondas.Application.Features.Autenticacao.Commands;

public record LoginCommand(string NomeUsuario, string Senha) : IRequest<string>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.NomeUsuario).NotEmpty().WithMessage("Nome de usuário obrigatório.");
        RuleFor(x => x.Senha).NotEmpty().WithMessage("Senha obrigatória.");
    }
}