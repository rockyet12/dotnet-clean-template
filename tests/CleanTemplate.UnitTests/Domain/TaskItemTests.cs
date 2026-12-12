using CleanTemplate.Domain;
using CleanTemplate.Domain.Tasks;

namespace CleanTemplate.UnitTests.Domain;

public sealed class TaskItemTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_InicializaLaTarea()
    {
        var task = TaskItem.Create(TaskTitle.Create("comprar pan"), "  ir al almacén  ", Now);

        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.Equal("comprar pan", task.Title.Value);
        Assert.Equal("ir al almacén", task.Description);
        Assert.False(task.IsCompleted);
        Assert.Null(task.CompletedAt);
        Assert.Equal(Now, task.CreatedAt);
    }

    [Fact]
    public void Create_DescripcionEnBlancoQuedaNula()
    {
        var task = TaskItem.Create(TaskTitle.Create("tarea"), "   ", Now);

        Assert.Null(task.Description);
    }

    [Fact]
    public void Complete_MarcaComoCompletada()
    {
        var task = TaskItem.Create(TaskTitle.Create("tarea"), null, Now);
        var later = Now.AddHours(1);

        task.Complete(later);

        Assert.True(task.IsCompleted);
        Assert.Equal(later, task.CompletedAt);
    }

    [Fact]
    public void Complete_DosVecesLanzaExcepcion()
    {
        var task = TaskItem.Create(TaskTitle.Create("tarea"), null, Now);
        task.Complete(Now);

        Assert.Throws<DomainException>(() => task.Complete(Now));
    }
}
