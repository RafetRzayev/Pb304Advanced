using OverdraftPractise.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OverdraftPractise
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private OverdraftAccount _overdraftAccount;
        private BankAccount _savingAccount;

        public MainWindow()
        {
            InitializeComponent();
            _savingAccount = new BankAccount(500);
            _savingAccount.OverdraftEvent += _savingAccount_OverdraftEvent;
            _overdraftAccount = new OverdraftAccount(1000);
            _overdraftAccount.OverdraftEvent += _savingAccount_OverdraftEvent;
            _overdraftAccount.SavingAccount = _savingAccount;
            LoadBalances();
        }

        private void _savingAccount_OverdraftEvent(object? sender, EventArgs e)
        {
            if (sender is OverdraftAccount overdraftAccount)
            {
                decimal amount = ((OverdraftEventArg)e).Amount;

                MessageBox.Show($"Overdraft occurred. Amount: {amount - overdraftAccount.Balance - overdraftAccount.SavingAccount.Balance}");

                return;
            }

            if(sender is BankAccount bankAccount)
            {
                decimal amount = ((OverdraftEventArg)e).Amount;
                MessageBox.Show($"Overdraft occurred. Amount: {amount - bankAccount.Balance}");
            }            
        }

        private void _overdaftAccount_OverdraftEvent(object? sender, EventArgs e)
        {
            OverdraftAccount bankAccount = (OverdraftAccount)sender;
            decimal amount = ((OverdraftEventArg)e).Amount;

            MessageBox.Show($"Overdraft occurred. Amount: {amount - bankAccount.Balance - bankAccount.SavingAccount.Balance}");
        }

        private void LoadBalances()
        {
            txtMainAccountBalance.Text = _overdraftAccount.Balance.ToString();
            txtSavingAccountBalance.Text = _overdraftAccount.SavingAccount.Balance.ToString();
            txtWithdraftAmount.Text = "";
            txtMainAccountDepositAmount.Text = "";
            txtSavingAccountDepositAmount.Text = "";
            txtSavingAccountWithdraftAmount.Text = "";
        }

        private void btnMainAccountDeposit_Click(object sender, RoutedEventArgs e)
        {
            if(decimal.TryParse(txtMainAccountDepositAmount.Text, out decimal amount))
            {
                _overdraftAccount.Deposit(amount);
                LoadBalances();
            }
            else
            {
                MessageBox.Show("Invalid amount");
            }
        }

        private void btnMainAccountWithdraft_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(txtWithdraftAmount.Text, out decimal amount))
            {
                _overdraftAccount.Withdraw(amount);
                LoadBalances();
            }
            else
            {
                MessageBox.Show("Invalid amount");
            }
        }

        private void btnSavingAccountDeposit_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(txtSavingAccountDepositAmount.Text, out decimal amount))
            {
                _overdraftAccount.SavingAccount.Deposit(amount);
                LoadBalances();
            }
            else
            {
                MessageBox.Show("Invalid amount");
            }
        }

        private void btnSavingAccountWithdraft_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(txtSavingAccountWithdraftAmount.Text, out decimal amount))
            {
                _overdraftAccount.SavingAccount.Withdraw(amount);
                LoadBalances();
            }
            else
            {
                MessageBox.Show("Invalid amount");
            }
        }
    }
}