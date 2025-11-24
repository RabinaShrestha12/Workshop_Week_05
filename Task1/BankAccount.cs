using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class BankAccount
    {
        //private fields
        private string accountNumber;
        private double balance;

        // Constructor
        public BankAccount(string accNumber, double initialBalance)
        {
            accountNumber = accNumber;

            if (initialBalance <= 0)
            {
                throw new Exception("Initial balance must be greater than 0.");
            }

            balance = initialBalance;
        }

        // Readonly AccountNumber property
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Balance property (public get, private set)
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                {
                    balance = value;
                }
                else
                {
                    throw new Exception("Balance cannot be zero or negative.");
                }
            }
        }
        // Deposit method
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
                return;
            }

            Balance = Balance + amount;
            Console.WriteLine($"Deposited: {amount}");
        }


    
    // Withdraw method
    public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Insufficient funds!");
                return;
            }

            Balance = Balance - amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
    }

}
