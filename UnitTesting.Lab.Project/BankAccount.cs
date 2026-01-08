
namespace UnitTesting.Lab.Project;

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message) : base(message) { }
}

public class BankAccount
{
    public double Balance { get; private set; }
    public BankAccount(double startingBalance)
    {
        if (startingBalance < 0) throw new ArgumentException("Starting balance cannot be negative.");
        Balance = startingBalance;
    }

    public void Deposit(double amount)
    {
        if (amount <= 0) throw new ArgumentException("Deposit amount must be positive.");
        Balance += amount;
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0) throw new ArgumentException("Withdrawal amount must be positive.");
        if (amount > Balance) throw new InsufficientFundsException("Cannot withdraw more than the current balance.");
        Balance -= amount;
    }
}
