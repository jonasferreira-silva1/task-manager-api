using TaskManager.Api.DTOs;

namespace TaskManager.Api.Services;

/// <summary>Orquestra registro, hash de senha e emissão de token.</summary>
public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken = default);

    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default);
}
