using TaskManager.Api.Services;
using TaskManager.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// 1) CORS: allow your Vite dev server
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

// 2) Register services
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

// 3) Enable CORS BEFORE endpoints
app.UseCors("AllowFrontend");

// 4) (Optional) comment this out while debugging CORS if you have it
// app.UseHttpsRedirection();

// 5) Minimal API endpoints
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
