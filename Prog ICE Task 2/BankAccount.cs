using System;

public class BankAccount
{
    private string _accountHolder;

    // Public Property with validation
    public string AccountHolder
    {
        get => _accountHolder;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Account holder name cannot be empty.");
            }
            _accountHolder = value;
        }
    }

    // Public read-only, cannot be set directly from outside
    public double Balance { get; private set; }

    // Public read-only, assigned once via constructor
    public string AccountNumber { get; }

    // Constructor to initialize the account
    public BankAccount(string accountHolder, string accountNumber)
    {
        AccountHolder = accountHolder;
        AccountNumber = accountNumber;
        Balance = 0; // Starting balance
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"Deposited: {amount:C}. New Balance: {Balance:C}");
        }
        else
        {
            Console.WriteLine("Deposit error: Amount must be positive.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal error: Amount must be positive.");
        }
        else if (amount > Balance)
        {
            Console.WriteLine("Withdrawal error: Insufficient funds.");
        }
        else
        {
            Balance -= amount;
            Console.WriteLine($"Withdrew: {amount:C}. New Balance: {Balance:C}");
        }
    }

    public void DisplayAccountInfo()
    {
        Console.WriteLine("-----------------------------");
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Account Holder: {AccountHolder}");
        Console.WriteLine($"Current Balance: {Balance:C}");
        Console.WriteLine("-----------------------------");
    }
}