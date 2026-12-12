using CleanTemplate.Application.Abstractions;

namespace CleanTemplate.Application.Tasks;

public sealed class CompleteTaskHandler(
    ITaskRepository repository,
    IUnitOfWork unitOfWork,
    IClock clock)
{
    public async Task<TaskResponse?> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await repository.FindByIdAsync(id, cancellationToken);

        if (task is null)
        {
            return null;
        }

        task.Complete(clock.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TaskResponse.From(task);
    }
}
