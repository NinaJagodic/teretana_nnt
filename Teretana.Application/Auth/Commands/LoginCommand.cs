using FluentValidation;
using MediatR;

namespace Teretana.Application.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResult>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResult>
{
    private readonly IAuthService _auth;

    public LoginCommandHandler(IAuthService auth) => _auth = auth;

    public Task<AuthResult> Handle(LoginCommand request, CancellationToken ct)
        => _auth.LoginAsync(request.Email, request.Password, ct);
}