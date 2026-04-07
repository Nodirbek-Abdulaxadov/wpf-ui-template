using System.Windows;
using wpf_ui_template.ViewModels;
using wpf_ui_template.Views.Pages;
using Wpf.Ui;
using Wpf.Ui.Abstractions;
using Wpf.Ui.Controls;

namespace wpf_ui_template.Views.Windows;

public partial class MainWindow : FluentWindow
{
    private readonly INavigationService _navigationService;

    public MainWindowViewModel ViewModel { get; }

    public MainWindow(
        MainWindowViewModel viewModel,
        INavigationService navigationService,
        INavigationViewPageProvider pageProvider
    )
    {
        ViewModel = viewModel;
        _navigationService = navigationService;

        DataContext = ViewModel;
        InitializeComponent();

        RootNavigationView.SetPageProviderService(pageProvider);
        _navigationService.SetNavigationControl(RootNavigationView);

        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _navigationService.Navigate(typeof(DashboardPage));
    }
}