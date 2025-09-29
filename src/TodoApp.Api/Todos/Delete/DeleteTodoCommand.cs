using MediatR;

namespace TodoApp.Api.Todos.Delete;

public sealed record DeleteTodoCommand(long Id) : IRequest<bool>;