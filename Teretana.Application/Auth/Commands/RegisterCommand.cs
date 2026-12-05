using FluentValidation;
using MediatR;

namespace Teretana.Application.Auth.Commands;

public record RegisterCommand(string Email, string Password) : IRequest;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand>
{
    private readonly IAuthService _auth;

    public RegisterCommandHandler(IAuthService auth) => _auth = auth;

    public Task Handle(RegisterCommand request, CancellationToken ct)
        => _auth.RegisterAsync(request.Email, request.Password, ct);
}