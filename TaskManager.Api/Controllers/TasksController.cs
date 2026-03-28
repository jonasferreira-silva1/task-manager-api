using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.DTOs;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

/// <summary>
/// CRUD de tarefas — todas as rotas exigem cabeçalho Authorization: Bearer &lt;token&gt;.
/// </summary>
[Authorize]
[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _tasks;

    public TasksController(ITaskService tasks)
    {
        _tasks = tasks;
    }

    /// <summary>Lista tarefas do usuário autenticado (claim de e-mail).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TaskResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var email = GetUserEmail();
        var list = await _tasks.GetAllByUserEmailAsync(email, cancellationToken);
        return Ok(list);
    }

    /// <summary>Cria nova tarefa para o usuário autenticado.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<TaskResponseDto>> Create(
        [FromBody] TaskRequestDto dto,
        CancellationToken cancellationToken)
    {
        var email = GetUserEmail();
        var created = await _tasks.CreateAsync(dto, email, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    /// <summary>Atualiza tarefa existente se pertencer ao usuário.</summary>
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TaskResponseDto>> Update(
        long id,
        [FromBody] TaskRequestDto dto,
        CancellationToken cancellationToken)
    {
        var email = GetUserEmail();
        var updated = await _tasks.UpdateAsync(id, dto, email, cancellationToken);
        return Ok(updated);
    }

    /// <summary>Remove tarefa se pertencer ao usuário.</summary>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var email = GetUserEmail();
        await _tasks.DeleteAsync(id, email, cancellationToken);
        return NoContent();
    }

    /// <summary>E-mail colocado no JWT em login/register — usado para escopo dos dados.</summary>
    private string GetUserEmail()
    {
        var email = User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrEmpty(email))
            throw new UnauthorizedAccessException("Token sem identificação de usuário.");
        return email;
    }
}
