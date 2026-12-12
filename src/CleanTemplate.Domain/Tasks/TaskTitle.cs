namespace CleanTemplate.Domain.Tasks;

/// <summary>Título de una tarea: siempre válido, normalizado y con longitud acotada.</summary>
public sealed record TaskTitle
{
    public const int MaxLength = 120;

    public string Value { get; }

    private TaskTitle(string value) => Value = value;

    public static TaskTitle Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("El título de la tarea es obligatorio.");
        }

        var normalized = value.Trim();

        if (normalized.Length > MaxLength)
        {
            throw new DomainException($"El título no puede superar los {MaxLength} caracteres.");
        }

        return new TaskTitle(normalized);
    }

    public override string ToString() => Value;
}
