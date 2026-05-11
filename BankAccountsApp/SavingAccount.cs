using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccountsApp
{
    public class SavingAccount : BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingAccount(string owner, decimal interestRate) : base(owner + " ("+interestRate+"%)")
        {
            InterestRate = interestRate;
        }

        public override string Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                return "Deposit amount must be greater than zero.";
            }
            if (amount > 200000)
                return "AML Deposit Limit Reached";
            decimal interestAmount = (InterestRate / 100) * amount;
            Balance += amount + interestAmount;
            return "Successfully deposited.";

        }

        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                return "You can not Withdraw $" + amount;
            }
            if (amount > Balance)
                return "You don't have enough money";
            Balance -= amount;
            return "Successfully withdraw.";

        }

    }
}
