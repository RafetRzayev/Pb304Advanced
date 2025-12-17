using System.Reflection;

namespace DelegateAndEvents
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MoneyMarketAccount bankAccount = new MoneyMarketAccount(1000);
            bankAccount.OverdraftEvent += OverdraftDelegate;
            bankAccount.Withdraw(1200);
        }

        static void OverdraftDelegate(object sender, EventArgs overdraftEventArg)
        {
            BankAccount bankAccount = (BankAccount)sender;
            decimal amount = ((OverdraftEventArg)overdraftEventArg).Amount;
            Console.WriteLine("Overdraft occurred. " + (amount - bankAccount.Balance));
        }
    }

    public class BankAccount
    {
        public event EventHandler OverdraftEvent;

        public decimal Balance { get; private set; }

        public BankAccount(decimal balance)
        {
            Balance = balance;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");

            Balance += amount;
        }

        public virtual void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                OnOverdraftEvent(new OverdraftEventArg(amount));

                return;
            }

            Balance -= amount;
        }

        public void OnOverdraftEvent(OverdraftEventArg e)
        {
            if (OverdraftEvent != null)
                OverdraftEvent.Invoke(this, new OverdraftEventArg(e.Amount));
        }
    }

    public class MoneyMarketAccount : BankAccount
    {
        public MoneyMarketAccount(decimal balance) : base(balance)
        {
        }

        public override void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {         
                base.OnOverdraftEvent(new OverdraftEventArg(amount));
                return;
            }
        }
    }
    public class OverdraftEventArg : EventArgs
    {
        public decimal Amount { get; set; }
        public OverdraftEventArg(decimal amount)
        {
            Amount = amount;
        }
    }
}