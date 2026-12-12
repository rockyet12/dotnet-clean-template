using CleanTemplate.Application.Abstractions;
using CleanTemplate.Domain.Tasks;

namespace CleanTemplate.Application.Tasks;

public sealed class CreateTaskHandler(
    ITaskRepository repository,
    IUnitOfWork unitOfWork,
    IClock clock)
{
    public async Task<TaskResponse> HandleAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var title = TaskTitle.Create(request.Title);
        var task = TaskItem.Create(title, request.Description, clock.UtcNow);

        await repository.AddAsync(task, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TaskResponse.From(task);
    }
}
