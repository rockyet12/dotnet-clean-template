using CleanTemplate.Application.Abstractions;
using CleanTemplate.Domain.Tasks;

namespace CleanTemplate.UnitTests.Fakes;

internal sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _items = [];

    public IReadOnlyList<TaskItem> Items => _items;

    public Task<TaskItem?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(task => task.Id == id));

    public Task<IReadOnlyList<TaskItem>> ListAsync(
        bool? completed,
        CancellationToken cancellationToken = default)
    {
        var result = completed is null
            ? _items
            : _items.Where(task => task.IsCompleted == completed).ToList();

        return Task.FromResult<IReadOnlyList<TaskItem>>(result);
    }

    public Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _items.Add(task);
        return Task.CompletedTask;
    }

    public void Remove(TaskItem task) => _items.Remove(task);
}
