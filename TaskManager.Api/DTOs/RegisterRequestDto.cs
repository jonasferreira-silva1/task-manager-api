using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs;

/// <summary>Corpo da requisição POST /api/auth/register.</summary>
public record RegisterRequestDto(
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password,
    [MaxLength(200)] string? DisplayName);
