namespace Teretana.Application.Auth;

public record AuthResult(string Token, DateTime ExpiresAt, string Email, IReadOnlyList<string> Roles);

public interface IAuthService
{
    Task RegisterAsync(string email, string password, CancellationToken ct);
    Task<AuthResult> LoginAsync(string email, string password, CancellationToken ct);
}