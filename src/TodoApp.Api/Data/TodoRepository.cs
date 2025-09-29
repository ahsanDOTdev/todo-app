using System.Data;
using Dapper;
using MySqlConnector;
using TodoApp.Api.Domain;

namespace TodoApp.Api.Data;

public sealed class TodoRepository : ITodoRepository
{
   private readonly string _cs;

   public TodoRepository(IConfiguration config)
       => _cs = config.GetConnectionString("Default")!;

   private IDbConnection Create() => new MySqlConnection(_cs);

   public async Task<IReadOnlyList<Todo>> ListAsync(CancellationToken ct)
   {
       const string sql = @"SELECT Id, Title, Notes, DueDate, CreatedDate, ModifiedDate
                            FROM Todos
                            ORDER BY CreatedDate DESC";
       using var connection = Create();
       var rows = await connection.QueryAsync<Todo>(new CommandDefinition(sql, cancellationToken: ct));
       return rows.ToList();
   }
   
   public async Task<long> CreateAsync(Todo todo, CancellationToken ct)
   {
       const string sql = @"INSERT INTO Todos (Title, Notes, IsDone, DueDate, CreatedDate)
                            VALUES (@Title, @Notes, @IsDone, @DueDate, @CreatedDate);
                            SELECT LAST_INSERT_ID();";

       using var connection = Create();
       var id = await connection.ExecuteScalarAsync<long>(
           new CommandDefinition(sql, todo, cancellationToken: ct)
       );
       return id;
   }
   
   public async Task<Todo?> GetByIdAsync(long id, CancellationToken ct)
   {
       const string sql = @"SELECT Id, Title, Notes, IsDone, DueDate, CreatedDate, ModifiedDate
                            FROM Todos WHERE Id = @Id";
       using var connection = Create();
       return await connection.QuerySingleOrDefaultAsync<Todo>(
           new CommandDefinition(sql, new { Id = id }, cancellationToken: ct)
       );
   }
   
   public async Task<bool> UpdateAsync(Todo todo, CancellationToken ct)
   {
       const string sql = @"UPDATE Todos
                            SET Title = @Title,
                            Notes = @Notes,
                            IsDone = @IsDone,
                            DueDate = @DueDate,
                            ModifiedDate = @ModifiedDate
                            WHERE Id = @Id;";

       using var connection = Create();
       var affected = await connection.ExecuteAsync(
           new CommandDefinition(sql, todo, cancellationToken: ct)
       );
       return affected > 0;
   }
   
   public async Task<bool> DeleteAsync(long id, CancellationToken ct)
   {
       const string sql = "DELETE FROM Todos WHERE Id = @Id;";
       using var connection = Create();
       var affected = await connection.ExecuteAsync(
           new CommandDefinition(sql, new { Id = id }, cancellationToken: ct)
       );
       return affected > 0; 
   }
   
}