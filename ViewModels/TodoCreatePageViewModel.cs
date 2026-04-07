using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using wpf_ui_template.Services;
using wpf_ui_template.Views.Pages;
using Wpf.Ui;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.ViewModels;

public partial class TodoCreatePageViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoService _todoService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _titleInput = string.Empty;

    [ObservableProperty]
    private string _descriptionInput = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public TodoCreatePageViewModel(ITodoService todoService, INavigationService navigationService)
    {
        _todoService = todoService;
        _navigationService = navigationService;
    }

    public Task OnNavigatedToAsync()
    {
        TitleInput = string.Empty;
        DescriptionInput = string.Empty;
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
        if (string.IsNullOrWhiteSpace(TitleInput))
        {
            StatusMessage = "Title is required.";
            return;
        }

        _todoService.Add(TitleInput.Trim(), DescriptionInput.Trim());
        _navigationService.Navigate(typeof(TodoPageListPage));
    }

    [RelayCommand]
    private void Cancel()
    {
        _navigationService.Navigate(typeof(TodoPageListPage));
    }
}
