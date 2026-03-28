using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs;

/// <summary>Dados para criar ou atualizar uma tarefa.</summary>
public record TaskRequestDto(
    [Required, MaxLength(500)] string Title,
    [MaxLength(4000)] string? Description,
    string? Status);
