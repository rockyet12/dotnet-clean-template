using CleanTemplate.Domain;
using Microsoft.AspNetCore.Diagnostics;

namespace CleanTemplate.Api.ErrorHandling;

/// <summary>Traduce una regla de negocio incumplida en un 400 con ProblemDetails.</summary>
internal sealed class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not DomainException domainException)
        {
            return false;
        }

        logger.LogInformation("Regla de negocio incumplida: {Message}", domainException.Message);

        await Results.Problem(
                title: "Regla de negocio incumplida",
                detail: domainException.Message,
                statusCode: StatusCodes.Status400BadRequest)
            .ExecuteAsync(httpContext);

        return true;
    }
}
