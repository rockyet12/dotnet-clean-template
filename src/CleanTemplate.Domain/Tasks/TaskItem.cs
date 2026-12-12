namespace CleanTemplate.Domain.Tasks;

/// <summary>
/// Agregado raíz del ejemplo. Expone solo operaciones que respetan sus invariantes:
/// nace incompleta y solo puede completarse una vez.
/// </summary>
public sealed class TaskItem
{
    public Guid Id { get; private set; }

    public TaskTitle Title { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsCompleted { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    // Constructor privado sin parámetros para que EF Core materialice la entidad.
    private TaskItem()
    {
    }

    private TaskItem(Guid id, TaskTitle title, string? description, DateTimeOffset createdAt)
    {
        Id = id;
        Title = title;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        CreatedAt = createdAt;
    }

    public static TaskItem Create(TaskTitle title, string? description, DateTimeOffset now) =>
        new(Guid.NewGuid(), title, description, now);

    public void Complete(DateTimeOffset now)
    {
        if (IsCompleted)
        {
            throw new DomainException("La tarea ya está completada.");
        }

        IsCompleted = true;
        CompletedAt = now;
    }
}
