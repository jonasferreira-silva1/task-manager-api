using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Models;

namespace TaskManager.Api.Repositories;

/// <summary>Implementação do repositório de tarefas com consultas filtradas por e-mail do dono.</summary>
public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _db;

    public TaskRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TaskItem>> GetAllByUserEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _db.Tasks
            .AsNoTracking()
            .Include(t => t.User)
            .Where(t => t.User.Email == email)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskItem?> GetByIdAndUserEmailAsync(long id, string email, CancellationToken cancellationToken = default)
    {
        return await _db.Tasks
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id && t.User.Email == email, cancellationToken);
    }

    public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(cancellationToken);
        return task;
    }

    public async Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _db.Tasks.Update(task);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
