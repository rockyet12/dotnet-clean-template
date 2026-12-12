using CleanTemplate.Application.Abstractions;

namespace CleanTemplate.Application.Tasks;

public sealed class GetTaskHandler(ITaskRepository repository)
{
    public async Task<TaskResponse?> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await repository.FindByIdAsync(id, cancellationToken);
        return task is null ? null : TaskResponse.From(task);
    }
}
