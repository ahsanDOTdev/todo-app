using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MediatR;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Todos.Update;

public sealed class UpdateTodoCommand : IRequest<Todo?>
{
    [JsonIgnore]
    public long Id { get; init; }

    [Required, MaxLength(255)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(3500)]
    public string? Notes { get; init; }

    public bool IsDone { get; init; }

    public DateTime? DueDate { get; init; }
}