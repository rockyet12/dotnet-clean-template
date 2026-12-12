using CleanTemplate.Application.Abstractions;

namespace CleanTemplate.Infrastructure;

/// <summary>Reloj real de sistema. En tests se reemplaza por uno fijo.</summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
