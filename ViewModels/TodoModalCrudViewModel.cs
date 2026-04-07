using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using wpf_ui_template.Models;
using wpf_ui_template.Services;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.ViewModels;

public partial class TodoModalCrudViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoService _todoService;
    private readonly ITodoModalDialogService _dialogService;

    [ObservableProperty]
    private ObservableCollection<TodoItem> _items = [];

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public TodoModalCrudViewModel(ITodoService todoService, ITodoModalDialogService dialogService)
    {
        _todoService = todoService;
        _dialogService = dialogService;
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
    private void OpenCreateModal()
    {
        (bool isSaved, string title, string description, bool isCompleted) = _dialogService.ShowEditor("Create Todo");

        if (!isSaved)
        {
            return;
        }

        TodoItem created = _todoService.Add(title, description);

        if (isCompleted)
        {
            _todoService.Toggle(created.Id);
        }

        LoadTodos(created.Id);
        StatusMessage = "Todo created.";
    }

    [RelayCommand]
    private void OpenUpdateModal(TodoItem? item)
    {
        if (item is null)
        {
            return;
        }

        (bool isSaved, string title, string description, bool isCompleted) = _dialogService.ShowEditor("Update Todo", item);

        if (!isSaved)
        {
            return;
        }

        TodoItem updated = new()
        {
            Id = item.Id,
            Title = title,
            Description = description,
            IsCompleted = isCompleted,
            CreatedAt = item.CreatedAt
        };

        if (_todoService.Update(updated))
        {
            LoadTodos(updated.Id);
            StatusMessage = "Todo updated.";
            return;
        }

        StatusMessage = "Selected todo was not found.";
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

    private void LoadTodos(Guid? keepSelectionId = null)
    {
        Items = new ObservableCollection<TodoItem>(_todoService.GetAll());
    }
}
