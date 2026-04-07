using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using wpf_ui_template.Helpers;
using wpf_ui_template.Views.Windows;

namespace wpf_ui_template;

public partial class App : Application
{
	private readonly IHost _host;

	public App()
	{
		_host = Host.CreateDefaultBuilder()
			.ConfigureServices((_, services) =>
			{
				services.AddApplicationServices();
			})
			.Build();
	}

	protected override async void OnStartup(StartupEventArgs e)
	{
		await _host.StartAsync();

		MainWindow = _host.Services.GetRequiredService<MainWindow>();
		MainWindow.Show();

		base.OnStartup(e);
	}

	protected override async void OnExit(ExitEventArgs e)
	{
		await _host.StopAsync();
		_host.Dispose();

		base.OnExit(e);
	}
}

