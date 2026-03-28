using Microsoft.AspNetCore.Identity;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;
using TaskManager.Api.Security;

namespace TaskManager.Api.Services;

/// <summary>
/// Camada de negócio da autenticação — não expõe HTTP; apenas regras e persistência.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IJwtTokenService _jwt;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(IUserRepository users, IJwtTokenService jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (await _users.ExistsByEmailAsync(dto.Email, cancellationToken))
            throw new InvalidOperationException("Já existe um usuário com este e-mail.");

        var user = new User
        {
            Email = dto.Email.Trim().ToLowerInvariant(),
            DisplayName = dto.DisplayName
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _users.AddAsync(user, cancellationToken);

        var (token, expires) = _jwt.CreateToken(user);
        return new AuthResponseDto(token, user.Email, expires);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, cancellationToken);
        if (user is null)
            throw new UnauthorizedAccessException("Credenciais inválidas.");

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Credenciais inválidas.");

        var (token, expires) = _jwt.CreateToken(user);
        return new AuthResponseDto(token, user.Email, expires);
    }
}
