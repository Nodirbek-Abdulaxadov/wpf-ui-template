using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using wpf_ui_template.Models;
using wpf_ui_template.Services;
using wpf_ui_template.Views.Pages;
using Wpf.Ui;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.ViewModels;

public partial class TodoUpdatePageViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoService _todoService;
    private readonly ITodoEditorState _todoEditorState;
    private readonly INavigationService _navigationService;

    private TodoItem? _editingItem;

    [ObservableProperty]
    private string _titleInput = string.Empty;

    [ObservableProperty]
    private string _descriptionInput = string.Empty;

    [ObservableProperty]
    private bool _isCompletedInput;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public TodoUpdatePageViewModel(
        ITodoService todoService,
        ITodoEditorState todoEditorState,
        INavigationService navigationService)
    {
        _todoService = todoService;
        _todoEditorState = todoEditorState;
        _navigationService = navigationService;
    }

    public Task OnNavigatedToAsync()
    {
        if (_todoEditorState.EditableTodoId is null)
        {
            _navigationService.Navigate(typeof(TodoPageListPage));
            return Task.CompletedTask;
        }

        _editingItem = _todoService.GetAll().FirstOrDefault(x => x.Id == _todoEditorState.EditableTodoId.Value);

        if (_editingItem is null)
        {
            _navigationService.Navigate(typeof(TodoPageListPage));
            return Task.CompletedTask;
        }

        TitleInput = _editingItem.Title;
        DescriptionInput = _editingItem.Description;
        IsCompletedInput = _editingItem.IsCompleted;
        StatusMessage = string.Empty;

        return Task.CompletedTask;
    }

    public Task OnNavigatedFromAsync()
    {
        return Task.CompletedTask;
    }

    [RelayCommand]
    private void Save()
    {
        if (_editingItem is null)
        {
            _navigationService.Navigate(typeof(TodoPageListPage));
            return;
        }

        if (string.IsNullOrWhiteSpace(TitleInput))
        {
            StatusMessage = "Title is required.";
            return;
        }

        TodoItem updated = new()
        {
            Id = _editingItem.Id,
            Title = TitleInput.Trim(),
            Description = DescriptionInput.Trim(),
            IsCompleted = IsCompletedInput,
            CreatedAt = _editingItem.CreatedAt
        };

        if (_todoService.Update(updated))
        {
            _navigationService.Navigate(typeof(TodoPageListPage));
            return;
        }

        StatusMessage = "Selected todo was not found.";
    }

    [RelayCommand]
    private void Cancel()
    {
        _navigationService.Navigate(typeof(TodoPageListPage));
    }
}
