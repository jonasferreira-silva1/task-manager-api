using TaskManager.Api.Models;

namespace TaskManager.Api.Security;

/// <summary>Gera tokens JWT assinados com a chave configurada na aplicação.</summary>
public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}
