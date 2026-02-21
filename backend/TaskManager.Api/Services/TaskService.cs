using TaskManager.Domain.Entities;
using System.Text.Json;

namespace TaskManager.Api.Services;

public class TaskService
{
    // Changed for JSON - private readonly List<TaskItem> _tasks = new();
    
    // JSON List
    // Replaced to fix debug issue private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "Data", "tasks.json");
    private readonly string _filePath = Path.Combine(
        Directory.GetCurrentDirectory(),
        "Data",
        "tasks.json"
    );
    // Load tasks from JSON file
    private List<TaskItem> LoadTasks()
    {
        // if the fild doesnt exist return the empty list
        if (!File.Exists(_filePath))
        return new List<TaskItem>();

        // Read JSON text from file
        var json = File.ReadAllText(_filePath);

        // Deserialize JSON -> List<TaskItem>
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }

    //Save tasks back to JSON file
    private void SaveTasks(List<TaskItem> tasks)
    {
        
        // Serialize List to Json text
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
        {
            WriteIndented = true // makes teh file readable
        });

        // Write JSON to disk
        File.WriteAllText(_filePath, json);
    }

    // GetAll reads from JSON instead of memory
    public IEnumerable<TaskItem> GetAll()
    {
        return LoadTasks();
    }

    // Add now loads to modifies to save
    public void Add(TaskItem task)
    {
        var tasks = LoadTasks(); // Load current data

        task.Id = Guid.NewGuid();

        task.CreatedAt = DateTime.UtcNow;

        tasks.Add(task); // modify list
        SaveTasks(tasks); // write back to disk
    }
}
