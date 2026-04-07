using wpf_ui_template.Models;

namespace wpf_ui_template.Services;

public interface ITodoService
{
    event EventHandler? TodosChanged;

    IReadOnlyList<TodoItem> GetAll();

    TodoItem Add(string title, string description);

    bool Update(TodoItem item);

    bool Toggle(Guid id);

    bool Delete(Guid id);

    (int Total, int Completed, int Pending) GetSummary();
}