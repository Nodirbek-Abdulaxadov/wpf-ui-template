using System.Windows;
using wpf_ui_template.Models;
using wpf_ui_template.Views.Windows;

namespace wpf_ui_template.Services;

public sealed class TodoModalDialogService : ITodoModalDialogService
{
    public (bool IsSaved, string Title, string Description, bool IsCompleted) ShowEditor(string header, TodoItem? item = null)
    {
        TodoEditorDialogWindow dialog = new(header, item)
        {
            Owner = Application.Current?.MainWindow
        };

        bool isSaved = dialog.ShowDialog() == true;

        return (
            isSaved,
            dialog.TodoTitle.Trim(),
            dialog.TodoDescription.Trim(),
            dialog.IsCompleted
        );
    }

    public bool ShowDeleteConfirmation(string title)
    {
        TodoDeleteConfirmDialogWindow dialog = new(title)
        {
            Owner = Application.Current?.MainWindow
        };

        return dialog.ShowDialog() == true;
    }
}
