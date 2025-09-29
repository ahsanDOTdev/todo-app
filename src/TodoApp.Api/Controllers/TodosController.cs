using MediatR;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Api.Domain;
using TodoApp.Api.Todos.Create;
using TodoApp.Api.Todos.Update;
using TodoApp.Api.Todos.Delete;
using TodoApp.Api.Todos.GetById;
using TodoApp.Api.Todos.List;

namespace TodoApp.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TodosController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Todo>>> Get(CancellationToken ct)
        => Ok(await mediator.Send(new ListTodosQuery(), ct));
    
    [HttpPost]
    public async Task<ActionResult<Todo>> Create([FromBody] CreateTodoCommand cmd, CancellationToken ct)
    {
        var created = await mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    
    [HttpGet("{id:long}")]
    public async Task<ActionResult<Todo>> GetById(long id, CancellationToken ct)
    {
        var todo = await mediator.Send(new GetTodoByIdQuery(id), ct);
        return todo is null ? NotFound() : Ok(todo);
    }
    
    [HttpPut("{id:long}")]
    public async Task<ActionResult<Todo>> Update(long id, [FromBody] UpdateTodoCommand body, CancellationToken ct)
    {
        
        // route id is source of truth - this has been added to prevent exposing id for modification for put
        // Future improvement would be to use DTOs to have a cleaner seperation for data abstraction
        var cmd = new UpdateTodoCommand
        {
            Id      = id,
            Title   = body.Title,
            Notes   = body.Notes,
            IsDone  = body.IsDone,
            DueDate = body.DueDate
        };

        var updated = await mediator.Send(cmd, ct);
        return updated is null ? NotFound() : Ok(updated);
    }
    
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteTodoCommand(id), ct);
        
        // I've chosen to explicitly return 404 when nothing was deleted, but this could be made idempotent and always
        // return 204 - depending on specification.
        return deleted ? NoContent() : NotFound();
    }

}