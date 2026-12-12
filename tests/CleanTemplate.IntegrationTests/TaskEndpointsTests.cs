using System.Net;
using System.Net.Http.Json;
using CleanTemplate.Application.Tasks;

namespace CleanTemplate.IntegrationTests;

public sealed class TaskEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public TaskEndpointsTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Create_Devuelve201ConLaTarea()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/tasks",
            new CreateTaskRequest("  comprar pan ", "ir al almacén"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<TaskResponse>();
        Assert.NotNull(body);
        Assert.Equal("comprar pan", body!.Title);
        Assert.Equal("ir al almacén", body.Description);
        Assert.False(body.IsCompleted);
    }

    [Fact]
    public async Task Create_ConTituloVacio_Devuelve400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/tasks",
            new CreateTaskRequest("   ", null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task List_DevuelveLasTareasCreadas()
    {
        var created = await CreateTaskAsync("listar");

        var tasks = await _client.GetFromJsonAsync<List<TaskResponse>>("/api/tasks");

        Assert.NotNull(tasks);
        Assert.Contains(tasks!, task => task.Id == created.Id);
    }

    [Fact]
    public async Task Get_Inexistente_Devuelve404()
    {
        var response = await _client.GetAsync($"/api/tasks/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_Existente_DevuelveLaTarea()
    {
        var created = await CreateTaskAsync("buscar");

        var body = await _client.GetFromJsonAsync<TaskResponse>($"/api/tasks/{created.Id}");

        Assert.NotNull(body);
        Assert.Equal(created.Id, body!.Id);
        Assert.Equal("buscar", body.Title);
    }

    [Fact]
    public async Task Complete_MarcaLaTareaComoCompletada()
    {
        var created = await CreateTaskAsync("completar");

        var response = await _client.PostAsync($"/api/tasks/{created.Id}/complete", content: null);
        var body = await response.Content.ReadFromJsonAsync<TaskResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body!.IsCompleted);
        Assert.NotNull(body.CompletedAt);
    }

    [Fact]
    public async Task Complete_Inexistente_Devuelve404()
    {
        var response = await _client.PostAsync($"/api/tasks/{Guid.NewGuid()}/complete", content: null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_EliminaLaTarea()
    {
        var created = await CreateTaskAsync("borrar");

        var delete = await _client.DeleteAsync($"/api/tasks/{created.Id}");
        var after = await _client.GetAsync($"/api/tasks/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, after.StatusCode);
    }

    [Fact]
    public async Task Delete_Inexistente_Devuelve404()
    {
        var response = await _client.DeleteAsync($"/api/tasks/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_FiltraPorCompletadas()
    {
        var pending = await CreateTaskAsync("pendiente");
        var completed = await CreateTaskAsync("completada");
        await _client.PostAsync($"/api/tasks/{completed.Id}/complete", content: null);

        var done = await _client.GetFromJsonAsync<List<TaskResponse>>("/api/tasks?completed=true");
        var todo = await _client.GetFromJsonAsync<List<TaskResponse>>("/api/tasks?completed=false");

        Assert.NotNull(done);
        Assert.NotNull(todo);
        Assert.Contains(done!, task => task.Id == completed.Id);
        Assert.DoesNotContain(done!, task => task.Id == pending.Id);
        Assert.Contains(todo!, task => task.Id == pending.Id);
        Assert.DoesNotContain(todo!, task => task.Id == completed.Id);
    }

    private async Task<TaskResponse> CreateTaskAsync(string title)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/tasks",
            new CreateTaskRequest(title, null));

        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TaskResponse>())!;
    }
}
