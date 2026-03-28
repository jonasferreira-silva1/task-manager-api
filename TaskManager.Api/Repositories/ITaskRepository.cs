using TaskManager.Api.Models;

namespace TaskManager.Api.Repositories;

/// <summary>Contrato de acesso às tarefas — consultas por usuário e persistência.</summary>
public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> GetAllByUserEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdAndUserEmailAsync(long id, string email, CancellationToken cancellationToken = default);

    Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task DeleteAsync(TaskItem task, CancellationToken cancellationToken = default);
}
