using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OverdraftPractise.Models
{
    public class BankAccount 
    {
        public event EventHandler OverdraftEvent;

        public BankAccount(decimal balance)
        {
            Balance = balance;
        }

        public decimal Balance { get; protected set; }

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

    public class OverdraftAccount : BankAccount
    {
        public OverdraftAccount(decimal balance) : base(balance)
        {
        }

        public BankAccount SavingAccount { get; set; } = null!;

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");
            base.Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount > Balance + SavingAccount.Balance)
            {
                base.OnOverdraftEvent(new OverdraftEventArg(amount));
                return;
            }

            if (amount > Balance)
            {
                SavingAccount.Withdraw(amount - Balance);
                Balance = 0;
            }
            else
            {
                Balance -= amount;
            }
        }
    }

    public class OverdraftEventArg : EventArgs
    {
        public decimal Amount { get; }
        public OverdraftEventArg(decimal amount)
        {
            Amount = amount;
        }
    }
}
