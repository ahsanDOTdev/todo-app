using System.Threading;
using System.Threading.Tasks;
using Moq;
using TodoApp.Api.Data;
using TodoApp.Api.Domain;
using TodoApp.Api.Todos.List;
using Xunit;

namespace TodoApp.Tests.Handlers;

public class ListTodosHandlerTests
{
    [Fact]
    public async Task Returns_List_From_Repository()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);
        repository.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Todo> {
                new() { Id = 1, Title = "A", CreatedDate = DateTime.UtcNow },
                new() { Id = 2, Title = "B", CreatedDate = DateTime.UtcNow },
                new() { Id = 3, Title = "C", CreatedDate = DateTime.UtcNow }
            });

        var handler = new ListTodosHandler(repository.Object);

        var items = await handler.Handle(new ListTodosQuery(), CancellationToken.None);

        Assert.Equal(3, items.Count);
        Assert.Collection(items,
            t => Assert.Equal(1, t.Id),
            t => Assert.Equal(2, t.Id),
            t => Assert.Equal(3, t.Id));
        repository.VerifyAll();
    }
}