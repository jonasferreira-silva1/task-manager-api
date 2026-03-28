namespace TaskManager.Api.Models;

/// <summary>
/// Entidade de usuário — representa quem pode criar e listar tarefas.
/// A senha nunca é armazenada em texto puro; apenas o hash (PBKDF2 via PasswordHasher).
/// </summary>
public class User
{
    public long Id { get; set; }

    /// <summary>E-mail único usado no login e como identificador nas claims JWT.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Hash da senha gerado pelo PasswordHasher do ASP.NET Core.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Nome opcional para exibição.</summary>
    public string? DisplayName { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
