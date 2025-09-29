using MediatR;
using TodoApp.Api.Data;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Todos.Create;

public sealed class CreateTodoHandler : IRequestHandler<CreateTodoCommand, Todo>
{
    private readonly ITodoRepository _repository;
    public CreateTodoHandler(ITodoRepository repository) => _repository = repository;

    public async Task<Todo> Handle(CreateTodoCommand request, CancellationToken ct)
    {
        var entity = new Todo
        {
            Title = request.Title,
            Notes = request.Notes,
            IsDone = false,                  
            DueDate = request.DueDate,
            CreatedDate = DateTime.UtcNow
        };

        var id = await _repository.CreateAsync(entity, ct);

        var created = await _repository.GetByIdAsync(id, ct);
        if (created is null)
            throw new InvalidOperationException($"Todo with id {id} was not found.");
        return created;
    }
}