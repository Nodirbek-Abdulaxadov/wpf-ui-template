using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using wpf_ui_template.Views.Pages;
using Wpf.Ui.Controls;

namespace wpf_ui_template.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string _applicationTitle = "Admin Dashboard";

    [ObservableProperty]
    private ICollection<object> _menuItems = new ObservableCollection<object>();

    [ObservableProperty]
    private ICollection<object> _footerMenuItems = new ObservableCollection<object>();

    public MainWindowViewModel()
    {
        MenuItems = new ObservableCollection<object>
        {
            new NavigationViewItem
            {
                Content = "Dashboard",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
                TargetPageType = typeof(DashboardPage)
            },
            new NavigationViewItem
            {
                Content = "Todo1 CRUD",
                Icon = new SymbolIcon { Symbol = SymbolRegular.CheckmarkCircle24 },
                TargetPageType = typeof(TodoPageListPage)
            },
            new NavigationViewItem
            {
                Content = "Todo1 CRUD (Modal)",
                Icon = new SymbolIcon { Symbol = SymbolRegular.CheckmarkCircle24 },
                TargetPageType = typeof(TodoModalCrudPage)
            }
        };

        FooterMenuItems = new ObservableCollection<object>
        {
            new NavigationViewItem
            {
                Content = "Settings",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 },
                TargetPageType = typeof(SettingsPage)
            }
        };
    }
}