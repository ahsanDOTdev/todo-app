using System.Threading;
using System.Threading.Tasks;
using Moq;
using TodoApp.Api.Data;
using TodoApp.Api.Todos.Delete;
using Xunit;

namespace TodoApp.Tests.Handlers;

public class DeleteTodoHandlerTests
{
    [Fact]
    public async Task Returns_True_When_Deleted()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);
        repository.Setup(r => r.DeleteAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new DeleteTodoHandler(repository.Object);
        var result = await handler.Handle(new DeleteTodoCommand(10), CancellationToken.None);

        Assert.True(result);
        repository.VerifyAll();
    }

    [Fact]
    public async Task Returns_False_When_NotFound()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);
        repository.Setup(r => r.DeleteAsync(20, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var handler = new DeleteTodoHandler(repository.Object);
        var result = await handler.Handle(new DeleteTodoCommand(20), CancellationToken.None);

        Assert.False(result);
        repository.VerifyAll();
    }
}