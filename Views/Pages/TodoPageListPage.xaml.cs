using wpf_ui_template.ViewModels;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.Views.Pages;

public partial class TodoPageListPage : INavigableView<TodoPageListViewModel>
{
    public TodoPageListViewModel ViewModel { get; }

    public TodoPageListPage(TodoPageListViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;
        InitializeComponent();
    }
}
