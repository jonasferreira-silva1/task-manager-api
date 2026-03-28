namespace TaskManager.Api.DTOs;

/// <summary>Resposta com JWT após login ou registro bem-sucedido.</summary>
public record AuthResponseDto(string Token, string Email, DateTime ExpiresAtUtc);
