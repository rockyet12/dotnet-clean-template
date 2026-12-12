using CleanTemplate.Domain.Tasks;

namespace CleanTemplate.Application.Tasks;

public sealed record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    bool IsCompleted,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt)
{
    public static TaskResponse From(TaskItem task) => new(
        task.Id,
        task.Title.Value,
        task.Description,
        task.IsCompleted,
        task.CreatedAt,
        task.CompletedAt);
}
