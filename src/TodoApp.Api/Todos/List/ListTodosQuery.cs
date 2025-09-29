using MediatR;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Todos.List;

public sealed record ListTodosQuery() : IRequest<IReadOnlyList<Todo>>;