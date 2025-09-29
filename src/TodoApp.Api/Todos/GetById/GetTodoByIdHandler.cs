using MediatR;
using TodoApp.Api.Data;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Todos.GetById;

public sealed class GetTodoByIdHandler : IRequestHandler<GetTodoByIdQuery, Todo?>
{
    private readonly ITodoRepository _repository;
    public GetTodoByIdHandler(ITodoRepository repository) => _repository = repository;

    public Task<Todo?> Handle(GetTodoByIdQuery request, CancellationToken ct)
        => _repository.GetByIdAsync(request.Id, ct);
}