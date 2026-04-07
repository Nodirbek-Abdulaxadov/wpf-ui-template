using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using wpf_ui_template.Models;
using wpf_ui_template.Services;
using wpf_ui_template.Views.Pages;
using Wpf.Ui;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.ViewModels;

public partial class TodoPageListViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoService _todoService;
    private readonly ITodoEditorState _todoEditorState;
    private readonly ITodoModalDialogService _dialogService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private ObservableCollection<TodoItem> _items = [];

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public TodoPageListViewModel(
        ITodoService todoService,
        ITodoEditorState todoEditorState,
        ITodoModalDialogService dialogService,
        INavigationService navigationService)
    {
        _todoService = todoService;
        _todoEditorState = todoEditorState;
        _dialogService = dialogService;
        _navigationService = navigationService;

        LoadTodos();
    }

    public Task OnNavigatedToAsync()
    {
        LoadTodos();
        return Task.CompletedTask;
    }

    public Task OnNavigatedFromAsync()
    {
        return Task.CompletedTask;
    }

    [RelayCommand]
    private void OpenCreatePage()
    {
        _todoEditorState.EditableTodoId = null;
        _navigationService.Navigate(typeof(TodoCreatePage));
    }

    [RelayCommand]
    private void OpenUpdatePage(TodoItem? item)
    {
        if (item is null)
        {
            return;
        }

        _todoEditorState.EditableTodoId = item.Id;
        _navigationService.Navigate(typeof(TodoUpdatePage));
    }

    [RelayCommand]
    private void DeleteSelectedTodo(TodoItem? item)
    {
        if (item is null)
        {
            return;
        }

        if (!_dialogService.ShowDeleteConfirmation(item.Title))
        {
            return;
        }

        if (_todoService.Delete(item.Id))
        {
            LoadTodos();
            StatusMessage = "Todo deleted.";
            return;
        }

        StatusMessage = "Selected todo was not found.";
    }

    [RelayCommand]
    private void Refresh()
    {
        LoadTodos();
    }

    private void LoadTodos()
    {
        Items = new ObservableCollection<TodoItem>(_todoService.GetAll());
    }
}
