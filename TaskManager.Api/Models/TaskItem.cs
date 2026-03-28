namespace TaskManager.Api.Models;

/// <summary>
/// Estados possíveis de uma tarefa — persistidos como string no PostgreSQL.
/// Nome <c>TaskWorkStatus</c> evita conflito com <see cref="System.Threading.Tasks.TaskStatus"/>.
/// </summary>
public enum TaskWorkStatus
{
    Pending,
    InProgress,
    Done
}

/// <summary>
/// Entidade principal do domínio: uma tarefa pertence a um usuário.
/// Nome <c>TaskItem</c> evita conflito com <see cref="System.Threading.Tasks.Task"/>.
/// </summary>
public class TaskItem
{
    public long Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskWorkStatus Status { get; set; } = TaskWorkStatus.Pending;

    public long UserId { get; set; }

    public User User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
