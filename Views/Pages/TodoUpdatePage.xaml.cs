using wpf_ui_template.ViewModels;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.Views.Pages;

public partial class TodoUpdatePage : INavigableView<TodoUpdatePageViewModel>
{
    public TodoUpdatePageViewModel ViewModel { get; }

    public TodoUpdatePage(TodoUpdatePageViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;
        InitializeComponent();
    }
}
