using System.Threading;
using System.Threading.Tasks;
using Moq;
using TodoApp.Api.Data;
using TodoApp.Api.Domain;
using TodoApp.Api.Todos.Update;
using Xunit;

namespace TodoApp.Tests.Handlers;

public class UpdateTodoHandlerTests
{
    [Fact]
    public async Task Returns_Updated_When_Exists()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);
        var existing = new Todo
        {
            Id = 10, Title = "Old Todo Item", Notes = null, IsDone = false,
            DueDate = null, CreatedDate = DateTime.UtcNow.AddDays(-1), ModifiedDate = null
        };

        repository.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        repository.Setup(r => r.UpdateAsync(It.Is<Todo>(t => t.Id == 10 && t.Title == "New Todo Item"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        repository.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Todo
            {
                Id = 10, Title = "New Todo Item", Notes = "now with notes", IsDone = true,
                DueDate = null, CreatedDate = existing.CreatedDate, ModifiedDate = DateTime.UtcNow
            });

        var handler = new UpdateTodoHandler(repository.Object);

        var result = await handler.Handle(new UpdateTodoCommand
        {
            Id = 10, Title = "New Todo Item", Notes = "now with notes", IsDone = true, DueDate = null
        }, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(10L, result!.Id);
        Assert.Equal("New Todo Item", result.Title);
        repository.VerifyAll();
    }

    [Fact]
    public async Task Returns_Null_When_NotFound()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);
        repository.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Todo?)null);

        var handler = new UpdateTodoHandler(repository.Object);

        var result = await handler.Handle(new UpdateTodoCommand
        {
            Id = 999, Title = "This todo shouldnt exist"
        }, CancellationToken.None);

        Assert.Null(result);
        repository.VerifyAll();
    }

    [Fact]
    public async Task Throws_If_Update_Affected_Zero_Rows()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);
        var existing = new Todo { Id = 2, Title = "Old", CreatedDate = DateTime.UtcNow.AddDays(-2) };

        repository.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        repository.Setup(r => r.UpdateAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var handler = new UpdateTodoHandler(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new UpdateTodoCommand { Id = 2, Title = "New" }, CancellationToken.None));
    }

    [Fact]
    public async Task Throws_If_ReRead_Missing_After_Update()
    {
        var repository = new Mock<ITodoRepository>(MockBehavior.Strict);
        var existing = new Todo { Id = 3, Title = "Old", CreatedDate = DateTime.UtcNow.AddDays(-2) };

        repository.SetupSequence(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing)                
            .ReturnsAsync((Todo?)null);           

        repository.Setup(r => r.UpdateAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new UpdateTodoHandler(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new UpdateTodoCommand { Id = 3, Title = "New" }, CancellationToken.None));
    }
}