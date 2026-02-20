using TaskManager.Domain.Entities;

namespace TaskManager.Api.Services;

public class TaskService
{
    private readonly List<TaskItem> _tasks = new();

    public IEnumerable<TaskItem> GetAll()
    {
        return _tasks;
    }

    public void Add(TaskItem task)
    {
        task.Id = Guid.NewGuid();
        task.CreatedAt = DateTime.UtcNow;
        _tasks.Add(task);
    }
}
