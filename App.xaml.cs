using System.Configuration;
using System.Data;
using System.Windows;
using VaultTrack.Views;
using System.Linq;
using System;
using Microsoft.Extensions.DependencyInjection;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.BusinessLogic.Services;
using VaultTrack.Repositories.Services;
using VaultTrack.Repositories.Interfaces;
using VaultTrack.Repositories.Implementations;

namespace VaultTrack;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    //контейнер сервісів для  DI
    public static IServiceProvider? Services { get; private set; }

    public string CurrentAppLanguage { get; private set; } = "uk"; // Default language
    public event EventHandler? LanguageChanged;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Налаштовуємо DI-контейнер
        var services = new ServiceCollection();

        // Регіструємо існуючий інстанс SupabaseService як singleton (реєструємо и інтерфейс, і конкретний тип)
        services.AddSingleton<SupabaseService>(_ => SupabaseService.Instance);
        services.AddSingleton<ISupabaseService>(_ => SupabaseService.Instance);

        // Регіструємо репозиторії
        services.AddTransient<ITransactionRepository, TransactionRepository>();
        services.AddTransient<IUserBalanceRepository, UserBalanceRepository>();
        services.AddTransient<IAuthRepository, SupabaseAuthRepository>();

        // Регіструємо бізнес-сервіси
        services.AddSingleton<IFinanceService, FinanceServiceAdapter>();
        services.AddTransient<ITransactionService, TransactionService>();
        services.AddTransient<IAccountService, AccountService>();
        services.AddTransient<IInventoryService, InventoryService>();
        services.AddTransient<IItemExchangeService, ItemExchangeService>();
        services.AddTransient<INotificationService, NotificationService>();
        services.AddTransient<IAdminService, AdminService>();

        // Регіструємо MainViewModel (transient) через ITransactionService та IAuthRepository
        services.AddTransient<VaultTrack.Domains.ViewModels.MainViewModel>(sp => new VaultTrack.Domains.ViewModels.MainViewModel(sp.GetRequiredService<ITransactionService>(), sp.GetRequiredService<IAuthRepository>()));

        Services = services.BuildServiceProvider();

        // Додаємо глобальний обробник необроблених винятків
        this.DispatcherUnhandledException += App_DispatcherUnhandledException;

        // Показуємо LoginWindow як раніше (MainWindow буде створено після логіну)
        var loginWindow = new LoginWindow();
        Application.Current.MainWindow = loginWindow;
        loginWindow.Show();
    }

    private void App_DispatcherUnhandledException(object sender,
        System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        // Запобігаємо стандартній обробці винятку, яка може закрити додаток
        e.Handled = true;

        // Відображаємо інформацію про помилку
        MessageBox.Show(
            $"Виникла неочікувана помилка: {e.Exception.Message}\n\nСтек викликів:\n{e.Exception.StackTrace}",
            "Критична помилка",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        // Можливо, тут потрібно буде закрити додаток, якщо помилка критична
        // Application.Current.Shutdown();
    }

    public void ChangeLanguage(string language)
    {
        var newDictionary = new ResourceDictionary();

        // Pack URI к словарям, они находятся в Views/Resources
        string newSource;
        switch (language)
        {
            case "uk":
                newSource = "pack://application:,,,/VaultTrack;component/Views/Resources/Strings.uk.xaml";
                break;
            case "en":
                newSource = "pack://application:,,,/VaultTrack;component/Views/Resources/Strings.en.xaml";
                break;
            default:
                newSource = "pack://application:,,,/VaultTrack;component/Views/Resources/Strings.uk.xaml";
                break;
        }

        newDictionary.Source = new Uri(newSource, UriKind.Absolute);

        // Find and replace the existing language dictionary
        var oldDictionary = Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source != null && (d.Source.OriginalString.Contains("Strings.uk.xaml") || d.Source.OriginalString.Contains("Strings.en.xaml")));

        if (oldDictionary != null)
        {
            Resources.MergedDictionaries.Remove(oldDictionary);
        }

        Resources.MergedDictionaries.Add(newDictionary);
        CurrentAppLanguage = language; // Update the current language
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }
}
