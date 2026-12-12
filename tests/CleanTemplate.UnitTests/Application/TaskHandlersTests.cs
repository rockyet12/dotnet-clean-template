using CleanTemplate.Application.Tasks;
using CleanTemplate.Domain;
using CleanTemplate.Domain.Tasks;
using CleanTemplate.UnitTests.Fakes;

namespace CleanTemplate.UnitTests.Application;

public sealed class TaskHandlersTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Create_GuardaYDevuelveLaTarea()
    {
        var repository = new InMemoryTaskRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateTaskHandler(repository, unitOfWork, new FixedClock(Now));

        var response = await handler.HandleAsync(new CreateTaskRequest("  comprar pan ", "almacén"));

        Assert.Equal("comprar pan", response.Title);
        Assert.Equal("almacén", response.Description);
        Assert.False(response.IsCompleted);
        Assert.Single(repository.Items);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Create_ConTituloInvalidoNoPersiste()
    {
        var repository = new InMemoryTaskRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateTaskHandler(repository, unitOfWork, new FixedClock(Now));

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new CreateTaskRequest("   ", null)));

        Assert.Empty(repository.Items);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Get_DevuelveNullSiNoExiste()
    {
        var handler = new GetTaskHandler(new InMemoryTaskRepository());

        var response = await handler.HandleAsync(Guid.NewGuid());

        Assert.Null(response);
    }

    [Fact]
    public async Task Get_DevuelveLaTareaExistente()
    {
        var repository = new InMemoryTaskRepository();
        var task = await SeedAsync(repository, "comprar pan");
        var handler = new GetTaskHandler(repository);

        var response = await handler.HandleAsync(task.Id);

        Assert.NotNull(response);
        Assert.Equal(task.Id, response!.Id);
    }

    [Fact]
    public async Task List_FiltraPorEstado()
    {
        var repository = new InMemoryTaskRepository();
        await SeedAsync(repository, "pendiente");
        var completed = await SeedAsync(repository, "completada", complete: true);
        var handler = new ListTasksHandler(repository);

        var all = await handler.HandleAsync(null);
        var done = await handler.HandleAsync(true);
        var pending = await handler.HandleAsync(false);

        Assert.Equal(2, all.Count);
        Assert.Equal(completed.Id, Assert.Single(done).Id);
        Assert.Single(pending);
    }

    [Fact]
    public async Task Complete_MarcaLaTareaYGuardaCambios()
    {
        var repository = new InMemoryTaskRepository();
        var task = await SeedAsync(repository, "comprar pan");
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CompleteTaskHandler(repository, unitOfWork, new FixedClock(Now));

        var response = await handler.HandleAsync(task.Id);

        Assert.NotNull(response);
        Assert.True(response!.IsCompleted);
        Assert.Equal(Now, response.CompletedAt);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Complete_DevuelveNullSiNoExiste()
    {
        var repository = new InMemoryTaskRepository();
        var handler = new CompleteTaskHandler(repository, new FakeUnitOfWork(), new FixedClock(Now));

        var response = await handler.HandleAsync(Guid.NewGuid());

        Assert.Null(response);
    }

    [Fact]
    public async Task Delete_EliminaLaTareaYGuardaCambios()
    {
        var repository = new InMemoryTaskRepository();
        var task = await SeedAsync(repository, "comprar pan");
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DeleteTaskHandler(repository, unitOfWork);

        var deleted = await handler.HandleAsync(task.Id);

        Assert.True(deleted);
        Assert.Empty(repository.Items);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Delete_DevuelveFalseSiNoExiste()
    {
        var repository = new InMemoryTaskRepository();
        var handler = new DeleteTaskHandler(repository, new FakeUnitOfWork());

        var deleted = await handler.HandleAsync(Guid.NewGuid());

        Assert.False(deleted);
        Assert.Equal(0, new FakeUnitOfWork().SaveCount);
    }

    private static async Task<TaskItem> SeedAsync(
        InMemoryTaskRepository repository,
        string title,
        bool complete = false)
    {
        var task = TaskItem.Create(TaskTitle.Create(title), null, Now);

        if (complete)
        {
            task.Complete(Now);
        }

        await repository.AddAsync(task);
        return task;
    }
}
