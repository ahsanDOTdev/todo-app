using MediatR;
using TodoApp.Api.Data;

namespace TodoApp.Api.Todos.Delete;

public sealed class DeleteTodoHandler : IRequestHandler<DeleteTodoCommand, bool>
{
    private readonly ITodoRepository _repository;
    public DeleteTodoHandler(ITodoRepository repository) => _repository = repository;

    public Task<bool> Handle(DeleteTodoCommand request, CancellationToken ct)
        => _repository.DeleteAsync(request.Id, ct); 
}