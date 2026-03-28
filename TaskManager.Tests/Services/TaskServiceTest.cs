using Moq;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;
using TaskManager.Api.Services;
using Xunit;

namespace TaskManager.Tests.Services;

/// <summary>
/// Testes unitários do serviço de tarefas — dependências simuladas com Moq (equivalente ao Mockito em Java).
/// </summary>
public class TaskServiceTest
{
    [Fact]
    public async Task DeveCriarTarefaComSucesso()
    {
        const string email = "dev@teste.com";
        var user = new User { Id = 1, Email = email, PasswordHash = "hash" };
        var taskRepo = new Mock<ITaskRepository>();
        var userRepo = new Mock<IUserRepository>();

        userRepo
            .Setup(r => r.GetByEmailAsync(email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        taskRepo
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .Returns((TaskItem t, CancellationToken _) =>
            {
                t.Id = 42;
                return Task.FromResult(t);
            });

        var sut = new TaskService(taskRepo.Object, userRepo.Object);
        var dto = new TaskRequestDto("Comprar pão", "Integral", null);

        var result = await sut.CreateAsync(dto, email);

        Assert.Equal("Comprar pão", result.Title);
        Assert.Equal("Pending", result.Status);
        taskRepo.Verify(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeveLancarQuandoTarefaNaoExisteAoExcluir()
    {
        var taskRepo = new Mock<ITaskRepository>();
        var userRepo = new Mock<IUserRepository>();
        taskRepo
            .Setup(r => r.GetByIdAndUserEmailAsync(99L, "user@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        var sut = new TaskService(taskRepo.Object, userRepo.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.DeleteAsync(99L, "user@teste.com"));
    }
}
