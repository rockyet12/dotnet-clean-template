using CleanTemplate.Application.Abstractions;

namespace CleanTemplate.Application.Tasks;

public sealed class DeleteTaskHandler(ITaskRepository repository, IUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await repository.FindByIdAsync(id, cancellationToken);

        if (task is null)
        {
            return false;
        }

        repository.Remove(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
