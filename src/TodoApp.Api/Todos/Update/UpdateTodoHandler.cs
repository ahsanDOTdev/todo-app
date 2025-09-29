using MediatR;
using TodoApp.Api.Data;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Todos.Update;

public sealed class UpdateTodoHandler : IRequestHandler<UpdateTodoCommand, Todo?>
{
    private readonly ITodoRepository _repository;
    public UpdateTodoHandler(ITodoRepository repository) => _repository = repository;

    public async Task<Todo?> Handle(UpdateTodoCommand request, CancellationToken ct)
    {
        // check that the todo item exists, if it doesn't, then pass null to controller to return 404
        var existingTodo = await _repository.GetByIdAsync(request.Id, ct);
        if (existingTodo is null) return null;

        existingTodo.Title        = request.Title;
        existingTodo.Notes        = request.Notes;
        existingTodo.IsDone       = request.IsDone;
        existingTodo.DueDate      = request.DueDate;
        existingTodo.ModifiedDate = DateTime.UtcNow;

        // handle as error if no updated rows found 
        var ok = await _repository.UpdateAsync(existingTodo, ct);
        if (!ok)
            throw new InvalidOperationException($"Update operation found no affected rows for Todo id {request.Id}.");

        // Re-read from database to return the updated row and added check for todo item existing in db
        var updated = await _repository.GetByIdAsync(request.Id, ct);
        if (updated is null)
            throw new InvalidOperationException($"Todo id: {request.Id} not found after successful update operation.");

        return updated;
    }
}