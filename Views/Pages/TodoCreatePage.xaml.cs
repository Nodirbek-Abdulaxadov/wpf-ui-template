using wpf_ui_template.ViewModels;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.Views.Pages;

public partial class TodoCreatePage : INavigableView<TodoCreatePageViewModel>
{
    public TodoCreatePageViewModel ViewModel { get; }

    public TodoCreatePage(TodoCreatePageViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;
        InitializeComponent();
    }
}
