using CleanTemplate.Application.Tasks;
using CleanTemplate.Domain;

namespace CleanTemplate.Api.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks").WithTags("Tasks");

        group.MapPost("/", CreateAsync)
            .WithName("CreateTask")
            .Produces<TaskResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/", ListAsync)
            .WithName("ListTasks")
            .Produces<IReadOnlyList<TaskResponse>>();

        group.MapGet("/{id:guid}", GetByIdAsync)
            .WithName("GetTask")
            .Produces<TaskResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/complete", CompleteAsync)
            .WithName("CompleteTask")
            .Produces<TaskResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteAsync)
            .WithName("DeleteTask")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> CreateAsync(
        CreateTaskRequest request,
        CreateTaskHandler handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(request, cancellationToken);
        return Results.Created($"/api/tasks/{response.Id}", response);
    }

    private static async Task<IResult> ListAsync(
        bool? completed,
        ListTasksHandler handler,
        CancellationToken cancellationToken)
    {
        var tasks = await handler.HandleAsync(completed, cancellationToken);
        return Results.Ok(tasks);
    }

    private static async Task<IResult> GetByIdAsync(
        Guid id,
        GetTaskHandler handler,
        CancellationToken cancellationToken)
    {
        var task = await handler.HandleAsync(id, cancellationToken);
        return task is null ? Results.NotFound() : Results.Ok(task);
    }

    private static async Task<IResult> CompleteAsync(
        Guid id,
        CompleteTaskHandler handler,
        CancellationToken cancellationToken)
    {
        var task = await handler.HandleAsync(id, cancellationToken);
        return task is null ? Results.NotFound() : Results.Ok(task);
    }

    private static async Task<IResult> DeleteAsync(
        Guid id,
        DeleteTaskHandler handler,
        CancellationToken cancellationToken)
    {
        var deleted = await handler.HandleAsync(id, cancellationToken);
        return deleted ? Results.NoContent() : Results.NotFound();
    }
}
