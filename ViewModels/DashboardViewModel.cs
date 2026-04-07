using CommunityToolkit.Mvvm.ComponentModel;
using System.Threading.Tasks;
using wpf_ui_template.Services;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.ViewModels;

public partial class DashboardViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoService _todoService;

    [ObservableProperty]
    private int _totalTodos;

    [ObservableProperty]
    private int _completedTodos;

    [ObservableProperty]
    private int _pendingTodos;

    public DashboardViewModel(ITodoService todoService)
    {
        _todoService = todoService;
        _todoService.TodosChanged += OnTodosChanged;

        RefreshSummary();
    }

    public Task OnNavigatedToAsync()
    {
        RefreshSummary();
        return Task.CompletedTask;
    }

    public Task OnNavigatedFromAsync()
    {
        return Task.CompletedTask;
    }

    private void OnTodosChanged(object? sender, EventArgs e)
    {
        RefreshSummary();
    }

    private void RefreshSummary()
    {
        (int total, int completed, int pending) = _todoService.GetSummary();

        TotalTodos = total;
        CompletedTodos = completed;
        PendingTodos = pending;
    }
}