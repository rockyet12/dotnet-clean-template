using CleanTemplate.Application.Abstractions;
using CleanTemplate.Domain.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CleanTemplate.Infrastructure.Persistence;

public sealed class TaskRepository(AppDbContext dbContext) : ITaskRepository
{
    public Task<TaskItem?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Tasks.FirstOrDefaultAsync(task => task.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TaskItem>> ListAsync(
        bool? completed,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Tasks.AsQueryable();

        if (completed is not null)
        {
            query = query.Where(task => task.IsCompleted == completed);
        }

        return await query
            .OrderByDescending(task => task.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(TaskItem task, CancellationToken cancellationToken = default) =>
        dbContext.Tasks.AddAsync(task, cancellationToken).AsTask();

    public void Remove(TaskItem task) => dbContext.Tasks.Remove(task);
}
