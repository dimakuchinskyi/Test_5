using System.Windows;
using System.Text.RegularExpressions;
using VaultTrack.Domains.ViewModels;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.BusinessLogic.Services;
using VaultTrack.Repositories.Interfaces;
using VaultTrack.Repositories.Implementations;
using VaultTrack.Repositories.Services;

namespace VaultTrack.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow
    {
        private bool _isLoading;

        public LoginWindow()
        {
            InitializeComponent();
            LoginButton.Click += LoginButton_Click;
            RegisterButton.Click += RegisterButton_Click;
            
            // Add input validation
            EmailTextBox.TextChanged += ValidateInputs;
            PasswordBox.PasswordChanged += ValidateInputs;
        }

        private void ValidateInputs(object sender, RoutedEventArgs e)
        {
            bool isEmailValid = IsValidEmail(EmailTextBox.Text);
            bool isPasswordValid = !string.IsNullOrWhiteSpace(PasswordBox.Password);

            LoginButton.IsEnabled = isEmailValid && isPasswordValid;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void SetLoadingState(bool isLoading)
        {
            _isLoading = isLoading;
            LoginButton.IsEnabled = !isLoading;
            RegisterButton.IsEnabled = !isLoading;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }

        private void SwitchLanguage_Click(object sender, RoutedEventArgs e)
        {
            var app = (App)Application.Current;
            string currentLanguage = app.CurrentAppLanguage;
            string newLanguage = (currentLanguage == "uk") ? "en" : "uk";
            app.ChangeLanguage(newLanguage);
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isLoading) return;

            string email = EmailTextBox.Text;
            string password = PasswordBox.Password;

            try
            {
                SetLoadingState(true);

                // Получаем IAuthRepository через DI, если доступно
                var provider = App.Services;
                IAuthRepository? authRepo = null;
                if (provider != null)
                {
                    authRepo = provider.GetService(typeof(IAuthRepository)) as IAuthRepository;
                }

                if (authRepo == null)
                {
                    // fallback: создаём SupabaseAuthRepository поверх singleton SupabaseService
                    authRepo = new SupabaseAuthRepository(SupabaseService.Instance);
                }

                var session = await authRepo.SignIn(email, password);
                
                if (session != null)
                {
                    // Используем минимальный DI: берем MainViewModel из App.Services и передаем в MainWindow
                    MainViewModel? mainVm = null;
                    if (provider != null)
                    {
                        mainVm = provider.GetService(typeof(MainViewModel)) as MainViewModel;
                    }

                    if (mainVm == null)
                    {
                        // Попытка получить ITransactionService из контейнера и создать MainViewModel
                        var transactionSvc = provider?.GetService(typeof(ITransactionService)) as ITransactionService;
                        if (transactionSvc != null)
                        {
                            // Передаём authRepo в конструктор MainViewModel
                            mainVm = new MainViewModel(transactionSvc, authRepo);
                        }
                        else
                        {
                            // Фоллбек: создаём TransactionService вручную и передаём в MainViewModel
                            var manualSvc = new TransactionService(new TransactionRepository(SupabaseService.Instance), new FinanceServiceAdapter());
                            mainVm = new MainViewModel(manualSvc, authRepo);
                        }
                    }

                    var mainWindow = new MainWindow(mainVm);
                    Application.Current.MainWindow = mainWindow;
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Невірний email або пароль (сесія null).", "Помилка входу", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка входу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }
    }
}
