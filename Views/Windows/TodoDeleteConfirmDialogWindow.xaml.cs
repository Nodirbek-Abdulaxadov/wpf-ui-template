using System.Windows;
using Wpf.Ui.Controls;

namespace wpf_ui_template.Views.Windows;

public partial class TodoDeleteConfirmDialogWindow : FluentWindow
{
    public string Message { get; set; } = string.Empty;

    public TodoDeleteConfirmDialogWindow(string title)
    {
        Message = $"Delete '{title}' item?";

        DataContext = this;
        InitializeComponent();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
