using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccountsApp
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; } //Unique identifier for the account GUID = Globally Unique Identifier

        public decimal Balance { get; protected set; }

        public BankAccount(string owner) 
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        }

        public virtual string Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                return "Deposit amount must be greater than zero.";
            }
            if (amount > 200000)
                return "AML Deposit Limit Reached";
            Balance += amount;
            return "Successfully deposited.";

        }

        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                return "You can not Withdraw $"+amount;
            }
            if (amount > Balance)
                return "You don't have enough money";
            Balance -= amount;
            return "Successfully withdraw.";

        }
    }
}
