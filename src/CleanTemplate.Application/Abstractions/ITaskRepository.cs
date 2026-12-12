using CleanTemplate.Domain.Tasks;

namespace CleanTemplate.Application.Abstractions;

/// <summary>Puerto de persistencia de tareas. La aplicación no conoce EF Core.</summary>
public interface ITaskRepository
{
    Task<TaskItem?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaskItem>> ListAsync(bool? completed, CancellationToken cancellationToken = default);

    Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);

    void Remove(TaskItem task);
}
