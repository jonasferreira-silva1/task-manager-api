using TaskManager.Api.Models;

namespace TaskManager.Api.Repositories;

/// <summary>
/// Contrato de persistência de usuários — isola o serviço de detalhes do EF Core.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<User> AddAsync(User user, CancellationToken cancellationToken = default);
}
