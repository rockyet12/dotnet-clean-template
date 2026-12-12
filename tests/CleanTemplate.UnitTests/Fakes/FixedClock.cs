using CleanTemplate.Application.Abstractions;

namespace CleanTemplate.UnitTests.Fakes;

internal sealed class FixedClock(DateTimeOffset now) : IClock
{
    public DateTimeOffset UtcNow => now;
}
