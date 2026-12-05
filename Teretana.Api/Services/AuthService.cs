using System.Security.Claims;
using System.Text;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Teretana.Application.Auth;
using Teretana.Application.Exceptions;

namespace Teretana.Api.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<IdentityUser> _users;
    private readonly IConfiguration _config;

    public AuthService(UserManager<IdentityUser> users, IConfiguration config)
    {
        _users = users;
        _config = config;
    }

    public async Task RegisterAsync(string email, string password, CancellationToken ct)
    {
        var user = new IdentityUser { UserName = email, Email = email };
        var result = await _users.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code is "DuplicateUserName" or "DuplicateEmail"))
                throw new ConflictException("Korisnik sa ovim emailom već postoji.");

            throw new ValidationException(
            result.Errors.Select(e => new FluentValidation.Results.ValidationFailure("Registracija", e.Description)));
        }

        await _users.AddToRoleAsync(user, "Member");
    }

    public async Task<AuthResult> LoginAsync(string email, string password, CancellationToken ct)
    {
        var user = await _users.FindByEmailAsync(email);
        if (user is null || !await _users.CheckPasswordAsync(user, password))
            throw new AuthenticationFailedException("Neispravan email ili lozinka.");

        var roles = await _users.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var expires = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiryMinutes"] ?? "60"));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expires,
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new AuthResult(token, expires, user.Email!, roles.ToList());
    }
}