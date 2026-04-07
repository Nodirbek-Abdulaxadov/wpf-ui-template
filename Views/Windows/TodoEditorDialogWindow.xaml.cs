using System.Windows;
using wpf_ui_template.Models;
using Wpf.Ui.Controls;

namespace wpf_ui_template.Views.Windows;

public partial class TodoEditorDialogWindow : FluentWindow
{
    public string DialogTitle { get; set; } = string.Empty;

    public string TodoTitle { get; set; } = string.Empty;

    public string TodoDescription { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    public TodoEditorDialogWindow(string dialogTitle, TodoItem? item = null)
    {
        DialogTitle = dialogTitle;
        TodoTitle = item?.Title ?? string.Empty;
        TodoDescription = item?.Description ?? string.Empty;
        IsCompleted = item?.IsCompleted ?? false;

        DataContext = this;
        InitializeComponent();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TodoTitle))
        {
            System.Windows.MessageBox.Show(
                this,
                "Title is required.",
                "Validation",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning
            );
            return;
        }

        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
