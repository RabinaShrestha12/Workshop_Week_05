namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
     
                // Create bank account object
                BankAccount acc = new BankAccount("ACC12345", 1000);

                // Display account number
                Console.WriteLine("Account Number: " + acc.AccountNumber);

                // Deposit money
                acc.Deposit(500);

                // Withdraw money
                acc.Withdraw(200);

                // Show remaining balance
                Console.WriteLine("Remaining Balance: " + acc.Balance);
            
        }
    }
}
