using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Api.Controllers;
using TodoApp.Api.Domain;
using TodoApp.Api.Todos.Delete;
using TodoApp.Api.Todos.GetById;
using TodoApp.Api.Todos.Update;
using Xunit;

namespace TodoApp.Tests.Controllers;

public class TodosControllerTests
{
    [Fact]
    public async Task Delete_Returns_204_When_Deleted()
    {
        var mediator = new Mock<IMediator>(MockBehavior.Strict);
        mediator.Setup(m => m.Send(It.IsAny<DeleteTodoCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
        
        var controller = new TodosController(mediator.Object);

        var result = await controller.Delete(123, CancellationToken.None);

        var noContent = Assert.IsType<NoContentResult>(result);
        Assert.Equal(204, noContent.StatusCode);
        mediator.VerifyAll();
    }

    [Fact]
    public async Task Delete_Returns_404_When_NotFound()
    {
        var mediator = new Mock<IMediator>(MockBehavior.Strict);
        mediator.Setup(m => m.Send(It.IsAny<DeleteTodoCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

        var controller = new TodosController(mediator.Object);

        var result = await controller.Delete(123, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
        mediator.VerifyAll();
    }

    [Fact]
    public async Task GetById_Returns_404_When_Null()
    {
        var mediator = new Mock<IMediator>(MockBehavior.Strict);
        mediator.Setup(m => m.Send(It.IsAny<GetTodoByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Todo?)null);

        var controller = new TodosController(mediator.Object);

        var result = await controller.GetById(123, CancellationToken.None);

        var notFound = Assert.IsType<NotFoundResult>(result.Result);
        Assert.Equal(404, notFound.StatusCode);
        mediator.VerifyAll();
    }
}