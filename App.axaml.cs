using System;
using System.IO;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Language;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using BaseOnLine.Services;
using BaseOnLine.ViewModels;

namespace BaseOnLine;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        this.UseAtomUI(builder =>
        {
            builder.WithDefaultLanguageVariant(LanguageVariant.zh_CN);
            builder.WithDefaultTheme(IThemeManager.DEFAULT_THEME_ID);
            builder.UseAlibabaSansFont();
            builder.UseDesktopControls();
        });

        // 配置依赖注入
        ConfigureServices();
    }

    private void ConfigureServices()
    {
        var services = new ServiceCollection();

        // 配置数据库路径为程序执行目录下的Data文件夹
        var appDir = AppContext.BaseDirectory;
        var dataPath = Path.Combine(appDir, "Data");

        Directory.CreateDirectory(dataPath);
        var databasePath = Path.Combine(dataPath, "calculation_history.db");

        // 注册服务
        services.AddSingleton<IDatabaseService>(sp => new DatabaseService(databasePath));
        services.AddSingleton<ICalculationService, CalculationService>();
        services.AddSingleton<IHistoryService, HistoryService>();

        // 注册ViewModels
        services.AddTransient<MainViewModel>();
        services.AddTransient<HistoryViewModel>();

        // 注册Views
        services.AddTransient<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();

        // 初始化数据库
        var databaseService = _serviceProvider.GetRequiredService<IDatabaseService>();
        databaseService.InitializeAsync().Wait();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = _serviceProvider!.GetRequiredService<MainWindow>();
        }

        base.OnFrameworkInitializationCompleted();
    }

    public static T GetService<T>() where T : notnull
    {
        if ((Current as App)?._serviceProvider is not { } serviceProvider)
            throw new InvalidOperationException("Service provider not initialized");

        return serviceProvider.GetRequiredService<T>();
    }
}