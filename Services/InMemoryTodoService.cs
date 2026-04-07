using wpf_ui_template.Models;

namespace wpf_ui_template.Services;

public class InMemoryTodoService : ITodoService
{
    private readonly List<TodoItem> _items =
    [
        new TodoItem
        {
            Title = "Review weekly metrics",
            Description = "Check dashboard KPIs and export summary.",
            IsCompleted = false
        },
        new TodoItem
        {
            Title = "Prepare sprint board",
            Description = "Move backlog tasks to sprint.",
            IsCompleted = true
        }
    ];

    public event EventHandler? TodosChanged;

    public IReadOnlyList<TodoItem> GetAll()
    {
        return _items.Select(Clone).OrderByDescending(t => t.CreatedAt).ToList();
    }

    public TodoItem Add(string title, string description)
    {
        TodoItem item = new()
        {
            Title = title,
            Description = description,
            IsCompleted = false
        };

        _items.Add(item);
        OnTodosChanged();

        return Clone(item);
    }

    public bool Update(TodoItem item)
    {
        TodoItem? existing = _items.FirstOrDefault(x => x.Id == item.Id);

        if (existing is null)
        {
            return false;
        }

        existing.Title = item.Title;
        existing.Description = item.Description;
        existing.IsCompleted = item.IsCompleted;

        OnTodosChanged();

        return true;
    }

    public bool Toggle(Guid id)
    {
        TodoItem? existing = _items.FirstOrDefault(x => x.Id == id);

        if (existing is null)
        {
            return false;
        }

        existing.IsCompleted = !existing.IsCompleted;
        OnTodosChanged();

        return true;
    }

    public bool Delete(Guid id)
    {
        TodoItem? existing = _items.FirstOrDefault(x => x.Id == id);

        if (existing is null)
        {
            return false;
        }

        _items.Remove(existing);
        OnTodosChanged();

        return true;
    }

    public (int Total, int Completed, int Pending) GetSummary()
    {
        int total = _items.Count;
        int completed = _items.Count(x => x.IsCompleted);

        return (total, completed, total - completed);
    }

    private static TodoItem Clone(TodoItem item)
    {
        return new TodoItem
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt
        };
    }

    private void OnTodosChanged()
    {
        TodosChanged?.Invoke(this, EventArgs.Empty);
    }
}