using MediatR;
using TodoApp.Api.Data;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Todos.List;

public sealed class ListTodosHandler : IRequestHandler<ListTodosQuery, IReadOnlyList<Todo>>
{
    private readonly ITodoRepository _repository;
    public ListTodosHandler(ITodoRepository repository) => _repository = repository;

    public Task<IReadOnlyList<Todo>> Handle(ListTodosQuery request, CancellationToken ct)
        => _repository.ListAsync(ct);
}