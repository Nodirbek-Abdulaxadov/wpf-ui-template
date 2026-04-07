using Microsoft.Extensions.DependencyInjection;
using wpf_ui_template.Services;
using wpf_ui_template.ViewModels;
using wpf_ui_template.Views.Pages;
using wpf_ui_template.Views.Windows;
using Wpf.Ui;
using Wpf.Ui.Abstractions;
using Wpf.Ui.DependencyInjection;

namespace wpf_ui_template.Helpers;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<ITodoService, InMemoryTodoService>();
        services.AddSingleton<ITodoEditorState, TodoEditorState>();
        services.AddSingleton<ITodoModalDialogService, TodoModalDialogService>();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddNavigationViewPageProvider();

        services.AddSingleton<MainWindow>();
        services.AddSingleton<MainWindowViewModel>();

        services.AddTransient<DashboardPage>();
        services.AddTransient<DashboardViewModel>();

        services.AddTransient<TodoPage>();
        services.AddTransient<TodoViewModel>();

        services.AddTransient<TodoPageListPage>();
        services.AddTransient<TodoPageListViewModel>();

        services.AddTransient<TodoCreatePage>();
        services.AddTransient<TodoCreatePageViewModel>();

        services.AddTransient<TodoUpdatePage>();
        services.AddTransient<TodoUpdatePageViewModel>();

        services.AddTransient<TodoModalCrudPage>();
        services.AddTransient<TodoModalCrudViewModel>();

        services.AddTransient<SettingsPage>();
        services.AddTransient<SettingsViewModel>();

        return services;
    }
}