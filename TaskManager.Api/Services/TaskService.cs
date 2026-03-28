using TaskManager.Api.DTOs;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;

namespace TaskManager.Api.Services;

/// <summary>
/// Serviço de tarefas — valida pertencimento ao usuário antes de alterar ou remover.
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _tasks;
    private readonly IUserRepository _users;

    public TaskService(ITaskRepository tasks, IUserRepository users)
    {
        _tasks = tasks;
        _users = users;
    }

    public async Task<IReadOnlyList<TaskResponseDto>> GetAllByUserEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var list = await _tasks.GetAllByUserEmailAsync(email, cancellationToken);
        return list.Select(MapToDto).ToList();
    }

    public async Task<TaskResponseDto> CreateAsync(TaskRequestDto dto, string email, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByEmailAsync(email, cancellationToken)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        // Apenas UserId — evita anexar entidade rastreada desnecessariamente ao contexto.
        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Status = ParseStatus(dto.Status),
            UserId = user.Id
        };

        await _tasks.AddAsync(task, cancellationToken);
        return MapToDto(task);
    }

    public async Task<TaskResponseDto> UpdateAsync(long id, TaskRequestDto dto, string email, CancellationToken cancellationToken = default)
    {
        var task = await _tasks.GetByIdAndUserEmailAsync(id, email, cancellationToken);
        if (task is null)
            throw new KeyNotFoundException("Tarefa não encontrada.");

        task.Title = dto.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        task.Status = ParseStatus(dto.Status);

        await _tasks.UpdateAsync(task, cancellationToken);
        return MapToDto(task);
    }

    public async Task DeleteAsync(long id, string email, CancellationToken cancellationToken = default)
    {
        var task = await _tasks.GetByIdAndUserEmailAsync(id, email, cancellationToken);
        if (task is null)
            throw new KeyNotFoundException("Tarefa não encontrada.");

        await _tasks.DeleteAsync(task, cancellationToken);
    }

    private static TaskResponseDto MapToDto(TaskItem t) =>
        new(
            t.Id,
            t.Title,
            t.Description,
            t.Status.ToString(),
            t.CreatedAt);

    /// <summary>Converte string da API para enum — tolera nomes comuns em REST.</summary>
    private static TaskWorkStatus ParseStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return TaskWorkStatus.Pending;

        var s = status.Trim();
        if (Enum.TryParse<TaskWorkStatus>(s, true, out var parsed))
            return parsed;

        // Aliases úteis para clientes que enviam snake_case ou inglês alternativo
        if (string.Equals(s, "in_progress", StringComparison.OrdinalIgnoreCase))
            return TaskWorkStatus.InProgress;

        throw new ArgumentException("Status inválido. Use: Pending, InProgress ou Done.");
    }
}
