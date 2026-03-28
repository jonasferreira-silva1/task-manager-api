namespace TaskManager.Api.DTOs;

/// <summary>Representação da tarefa na API (sem expor entidade de domínio diretamente).</summary>
public record TaskResponseDto(
    long Id,
    string Title,
    string? Description,
    string Status,
    DateTime CreatedAtUtc);
