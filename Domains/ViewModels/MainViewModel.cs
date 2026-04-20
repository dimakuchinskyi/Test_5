using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Linq;
using System.ComponentModel;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Windows.Data;
using VaultTrack.Domains.Entities; // Ссылаемся на новые сущности
using VaultTrack.Controllers;
using VaultTrack.BusinessLogic.Interfaces; // Используем интерфейс ITransactionService
using VaultTrack.BusinessLogic.Services; // Для создания адаптера в parameterless ctor
using VaultTrack.Views;
using VaultTrack.Repositories.Interfaces;

namespace VaultTrack.Domains.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly TransactionController _transactionController;
        private readonly IAuthRepository _authRepository;
        private ObservableCollection<Transaction> _transactions;
        private decimal _totalIncome;
        private decimal _totalExpense;
        private decimal _balance;
        private string _searchText = string.Empty;

        // Конструктор по-умолчанию для дизайнера и совместимости
        public MainViewModel() : this(new VaultTrack.BusinessLogic.Services.TransactionService(new VaultTrack.Repositories.Implementations.TransactionRepository(VaultTrack.Repositories.Services.SupabaseService.Instance), new FinanceServiceAdapter()), new VaultTrack.Repositories.Implementations.SupabaseAuthRepository(VaultTrack.Repositories.Services.SupabaseService.Instance))
        {
        }

        // Новый конструктор, принимающий ITransactionService (используется DI в App.xaml.cs)
        public MainViewModel(ITransactionService transactionService, IAuthRepository authRepository)
        {
            // Инициализируем контроллер с переданным сервисом
            _transactionController = new TransactionController(transactionService);
            _authRepository = authRepository ?? throw new ArgumentNullException(nameof(authRepository));

            _transactions = new ObservableCollection<Transaction>();
            FilteredTransactions = CollectionViewSource.GetDefaultView(_transactions);
            FilteredTransactions.Filter = FilterPredicate;

            LoadTransactionsCommand = new RelayCommand(async _ => await LoadTransactionsAsync());
            AddTransactionCommand = new RelayCommand(_ => AddTransaction());
            EditTransactionCommand = new RelayCommand(EditTransaction, _ => SelectedTransaction != null);
            DeleteTransactionCommand = new RelayCommand(DeleteTransaction, param => param is Transaction);
        }

        public ObservableCollection<Transaction> Transactions
        {
            get => _transactions;
            set { _transactions = value; OnPropertyChanged(nameof(Transactions)); }
        }

        public decimal TotalIncome
        {
            get => _totalIncome;
            set { _totalIncome = value; OnPropertyChanged(nameof(TotalIncome)); }
        }

        public decimal TotalExpense
        {
            get => _totalExpense;
            set { _totalExpense = value; OnPropertyChanged(nameof(TotalExpense)); }
        }

        public decimal Balance
        {
            get => _balance;
            set { _balance = value; OnPropertyChanged(nameof(Balance)); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; FilteredTransactions.Refresh(); OnPropertyChanged(nameof(SearchText)); }
        }

        public ICollectionView FilteredTransactions { get; set; }
        public RelayCommand LoadTransactionsCommand { get; }
        public RelayCommand AddTransactionCommand { get; }
        public RelayCommand EditTransactionCommand { get; }
        public RelayCommand DeleteTransactionCommand { get; }

        private Transaction? _selectedTransaction;
        public Transaction? SelectedTransaction
        {
            get => _selectedTransaction;
            set
            {
                _selectedTransaction = value;
                OnPropertyChanged(nameof(SelectedTransaction));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private async Task LoadTransactionsAsync()
        {
            try
            {
                // Получаем текущего пользователя через authRepository
                var currentUserId = _authRepository.GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId)) return;

                var transactions = await _transactionController.GetAllTransactions(currentUserId);

                Transactions.Clear();
                foreach (var transaction in transactions.DistinctBy(t => t.Id))
                {
                    Transactions.Add(transaction);
                }
                
                UpdateSummaryData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task OnWindowLoadedAsync()
        {
            await LoadTransactionsAsync();
        }

        private void UpdateSummaryData()
        {
            try
            {
                // Логика расчетов теперь делегирована контроллеру (а он — бизнес-логике)
                Balance = _transactionController.GetCurrentBalance(Transactions);
                
                // Суммы для UI оставляем тут или тоже выносим в контроллер
                TotalIncome = Transactions.Where(t => t.Type == "Income").Sum(t => t.Amount);
                TotalExpense = Transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления итогов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void AddTransaction()
        {
            var currentUserId = _authRepository.GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserId)) return;

            if (!Guid.TryParse(currentUserId, out var parsedUserId)) return;

            var newTransaction = new Transaction
            {
                UserId = parsedUserId,
                Date = DateTime.Now,
                Amount = 0,
                Category = string.Empty,
                Description = string.Empty
            };
            
            var viewModel = new TransactionViewModel(newTransaction);
            var transactionWindow = new Views.TransactionWindow(viewModel);

            if (transactionWindow.ShowDialog() == true)
            {
                await LoadTransactionsAsync();
            }
        }

        private async void EditTransaction(object? parameter)
        {
            if (parameter is Transaction transactionToEdit)
            {
                var viewModel = new TransactionViewModel(transactionToEdit);
                var transactionWindow = new Views.TransactionWindow(viewModel);

                if (transactionWindow.ShowDialog() == true)
                {
                    // В реальном контроллере здесь был бы вызов _transactionController.Update(...)
                    await LoadTransactionsAsync();
                }
            }
        }

        private async void DeleteTransaction(object? parameter)
        {
            if (parameter is Transaction transaction)
            {
                var dialog = new ConfirmDialog($"Удалить '{transaction.Description}'?");
                if (dialog.ShowDialog() == true && dialog.Result)
                {
                    await _transactionController.Delete(transaction.Id);
                    Transactions.Remove(transaction);
                    UpdateSummaryData();
                }
            }
        }

        private bool FilterPredicate(object obj)
        {
            if (obj is not Transaction t) return false;
            if (!string.IsNullOrWhiteSpace(SearchText) && (t.Description == null || !t.Description.ToLower().Contains(SearchText.ToLower()))) return false;
            return true;
        }
    }
}