using wpf_ui_template.Models;

namespace wpf_ui_template.Services;

public interface ITodoModalDialogService
{
    (bool IsSaved, string Title, string Description, bool IsCompleted) ShowEditor(string header, TodoItem? item = null);

    bool ShowDeleteConfirmation(string title);
}
