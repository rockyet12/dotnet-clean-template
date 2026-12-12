using CleanTemplate.Application.Abstractions;

namespace CleanTemplate.Application.Tasks;

public sealed class ListTasksHandler(ITaskRepository repository)
{
    public async Task<IReadOnlyList<TaskResponse>> HandleAsync(
        bool? completed,
        CancellationToken cancellationToken = default)
    {
        var tasks = await repository.ListAsync(completed, cancellationToken);
        return tasks.Select(TaskResponse.From).ToList();
    }
}
