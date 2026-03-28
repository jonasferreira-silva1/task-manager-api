using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs;

/// <summary>Corpo da requisição POST /api/auth/login.</summary>
public record LoginRequestDto(
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password);
