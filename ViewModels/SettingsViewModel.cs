using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Wpf.Ui;
using Wpf.Ui.Appearance;

namespace wpf_ui_template.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IThemeService _themeService;

    [ObservableProperty]
    private string _appTitle = "Admin Dashboard";

    [ObservableProperty]
    private ApplicationTheme _selectedTheme;

    [ObservableProperty]
    private string _saveMessage = string.Empty;

    public IReadOnlyList<ApplicationTheme> ThemeOptions { get; } =
    [
        ApplicationTheme.Light,
        ApplicationTheme.Dark
    ];

    public SettingsViewModel(IThemeService themeService)
    {
        _themeService = themeService;

        SelectedTheme = _themeService.GetTheme();

        if (SelectedTheme is ApplicationTheme.Unknown or ApplicationTheme.HighContrast)
        {
            SelectedTheme = ApplicationTheme.Light;
        }
    }

    [RelayCommand]
    private void Save()
    {
        _themeService.SetTheme(SelectedTheme);
        SaveMessage = "Settings saved locally.";
    }
}