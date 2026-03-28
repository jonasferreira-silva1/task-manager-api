using TaskManager.Api.DTOs;

namespace TaskManager.Api.Services;

/// <summary>Regras de negócio das tarefas — escopo sempre filtrado pelo usuário autenticado.</summary>
public interface ITaskService
{
    Task<IReadOnlyList<TaskResponseDto>> GetAllByUserEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<TaskResponseDto> CreateAsync(TaskRequestDto dto, string email, CancellationToken cancellationToken = default);

    Task<TaskResponseDto> UpdateAsync(long id, TaskRequestDto dto, string email, CancellationToken cancellationToken = default);

    Task DeleteAsync(long id, string email, CancellationToken cancellationToken = default);
}
