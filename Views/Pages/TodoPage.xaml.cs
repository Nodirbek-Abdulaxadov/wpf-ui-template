using wpf_ui_template.ViewModels;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.Views.Pages;

public partial class TodoPage : INavigableView<TodoViewModel>
{
    public TodoViewModel ViewModel { get; }

    public TodoPage(TodoViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;
        InitializeComponent();
    }
}