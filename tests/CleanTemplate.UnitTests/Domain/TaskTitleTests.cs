using CleanTemplate.Domain;
using CleanTemplate.Domain.Tasks;

namespace CleanTemplate.UnitTests.Domain;

public sealed class TaskTitleTests
{
    [Fact]
    public void Create_RecortaLosEspacios()
    {
        var title = TaskTitle.Create("  comprar pan  ");

        Assert.Equal("comprar pan", title.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RechazaTituloVacio(string? value)
    {
        Assert.Throws<DomainException>(() => TaskTitle.Create(value));
    }

    [Fact]
    public void Create_RechazaTituloDemasiadoLargo()
    {
        var value = new string('a', TaskTitle.MaxLength + 1);

        Assert.Throws<DomainException>(() => TaskTitle.Create(value));
    }

    [Fact]
    public void Create_AceptaTituloEnElLimite()
    {
        var value = new string('a', TaskTitle.MaxLength);

        Assert.Equal(TaskTitle.MaxLength, TaskTitle.Create(value).Value.Length);
    }
}
