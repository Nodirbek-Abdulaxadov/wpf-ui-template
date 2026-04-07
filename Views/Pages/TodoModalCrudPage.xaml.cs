using wpf_ui_template.ViewModels;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.Views.Pages;

public partial class TodoModalCrudPage : INavigableView<TodoModalCrudViewModel>
{
    public TodoModalCrudViewModel ViewModel { get; }

    public TodoModalCrudPage(TodoModalCrudViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;
        InitializeComponent();
    }
}
