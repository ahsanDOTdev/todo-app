using MediatR;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Todos.GetById;

public sealed record GetTodoByIdQuery(long Id) : IRequest<Todo?>;