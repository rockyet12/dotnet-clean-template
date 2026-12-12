namespace CleanTemplate.Application.Abstractions;

/// <summary>Puerto de tiempo para que los casos de uso sean deterministas en tests.</summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
