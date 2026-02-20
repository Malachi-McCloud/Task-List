using TaskManager.Api.Services;
using TaskManager.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// 1. CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// 2. Services
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

// 3. CORS MUST be here, before endpoints
app.UseCors("AllowFrontend");

// 4. Disable HTTPS redirection during dev
// app.UseHttpsRedirection();

// 5. Endpoints
app.MapGet("/tasks", (TaskService service) =>
{
    return Results.Ok(service.GetAll());
});

app.MapPost("/tasks", (TaskService service, TaskItem task) =>
{
    service.Add(task);
    return Results.Created($"/tasks/{task.Id}", task);
});

app.Run();
