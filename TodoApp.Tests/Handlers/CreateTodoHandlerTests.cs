using System.Threading;
using System.Threading.Tasks;
using Moq;
using TodoApp.Api.Data;
using TodoApp.Api.Domain;
using TodoApp.Api.Todos.Create;
using Xunit;

namespace TodoApp.Tests.Handlers;

public class CreateTodoHandlerTests
{
    [Fact]
    public async Task Creates_And_Returns_Row()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);
        var now = DateTime.UtcNow;

        repository.Setup(r => r.CreateAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(123);

        repository.Setup(r => r.GetByIdAsync(123, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Todo
            {
                Id = 123,
                Title = "Complete tech test",
                Notes = "Remember to add tests",
                IsDone = false,
                DueDate = null,
                CreatedDate = now,
                ModifiedDate = null
            });

        var handler = new CreateTodoHandler(repository.Object);

        var result = await handler.Handle(
            new CreateTodoCommand { Title = "Complete tech test", Notes = "Remember to add tests", DueDate = null },
            CancellationToken.None);

        Assert.Equal(123, result.Id);
        Assert.Equal("Complete tech test", result.Title);
        repository.VerifyAll();
    }

    [Fact]
    public async Task Throws_If_Created_Row_Not_Found()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);

        repository.Setup(r => r.CreateAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(123);

        repository.Setup(r => r.GetByIdAsync(123, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Todo?)null);

        var handler = new CreateTodoHandler(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new CreateTodoCommand { Title = "Complete tech testX" }, CancellationToken.None));
    }
}