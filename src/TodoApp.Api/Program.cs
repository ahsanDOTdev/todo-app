using Dapper;
using MediatR;
using MySqlConnector;
using TodoApp.Api.Data;
using TodoApp.Api.Todos.List;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<ListTodosQuery>());

builder.Services.AddScoped<ITodoRepository, TodoRepository>();

var app = builder.Build();

var cs = app.Configuration.GetConnectionString("Default")!;
await EnsureDatabaseAsync(cs, app.Logger);


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

// app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task EnsureDatabaseAsync(string cs, ILogger logger)
{
    await using var connection = new MySqlConnection(cs);
    await connection.OpenAsync();

    const string sql = @"
CREATE TABLE IF NOT EXISTS Todos (
  Id BIGINT PRIMARY KEY AUTO_INCREMENT,
  Title VARCHAR(255) NOT NULL,
  Notes TEXT NULL,
  IsDone TINYINT(1) NOT NULL DEFAULT 0,
  DueDate DATETIME NULL,
  CreatedDate DATETIME NOT NULL,
  ModifiedDate DATETIME NULL
);";

    await connection.ExecuteAsync(sql);
    logger.LogInformation("Database ensured and table present.");
}
