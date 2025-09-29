using System.ComponentModel.DataAnnotations;
using MediatR;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Todos.Create;

public sealed class CreateTodoCommand : IRequest<Todo>
{
    [Required, MaxLength(255)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(3500)]
    public string? Notes { get; init; }

    public DateTime? DueDate { get; init; }
}