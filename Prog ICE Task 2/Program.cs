using System;

class Program
{
    static void Main(string[] args)
    {
        // Create an array to hold our two bank accounts
        BankAccount[] accounts = new BankAccount[2];

        for (int i = 0; i < 2; i++)
        {
            Console.WriteLine($"\n--- Setup Account {i + 1} ---");

            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Account Number: ");
            string accNumber = Console.ReadLine();

            // Instantiate the account
            try
            {
                accounts[i] = new BankAccount(name, accNumber);
                Console.WriteLine("Account created successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating account: {ex.Message}");
                i--; // Decrement to retry this iteration
                continue;
            }

            // Perform sample transactions
            Console.Write("Enter amount to deposit: ");
            if (double.TryParse(Console.ReadLine(), out double depositAmount))
            {
                accounts[i].Deposit(depositAmount);
            }

            Console.Write("Enter amount to withdraw: ");
            if (double.TryParse(Console.ReadLine(), out double withdrawAmount))
            {
                accounts[i].Withdraw(withdrawAmount);
            }

            accounts[i].DisplayAccountInfo();
        }

        Console.WriteLine("\nTesting complete. Press any key to exit.");
        Console.ReadKey();
    }
}