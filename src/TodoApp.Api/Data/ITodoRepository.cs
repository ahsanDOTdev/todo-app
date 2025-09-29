using TodoApp.Api.Domain;

namespace TodoApp.Api.Data;

public interface ITodoRepository
{
    Task<IReadOnlyList<Todo>> ListAsync(CancellationToken ct);
    
    Task<long> CreateAsync(Todo todo, CancellationToken ct);
    
    Task<Todo?> GetByIdAsync(long id, CancellationToken ct);
    
    Task<bool> UpdateAsync(Todo todo, CancellationToken ct);
    
    Task<bool> DeleteAsync(long id, CancellationToken ct);
}