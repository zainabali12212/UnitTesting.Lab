using NUnit.Framework;
using UnitTesting.Lab.Project;

namespace UnitTesting.Lab.Tests;

[TestFixture]
public class BankAccountTests
{
    [Test]
    public void Constructor_NegativeStartingBalance_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new BankAccount(-10));
    }

    [Test]
    public void Deposit_ValidAmount_UpdatesBalance()
    {
        var account = new BankAccount(100);
        account.Deposit(50);
        Assert.That(account.Balance, Is.EqualTo(150));
    }

    [Test]
    public void Deposit_NegativeAmount_ThrowsArgumentException()
    {
        var account = new BankAccount(100);
        Assert.Throws<ArgumentException>(() => account.Deposit(-50));
    }

    [Test]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        var account = new BankAccount(100);
        account.Withdraw(40);
        Assert.That(account.Balance, Is.EqualTo(60));
    }

    [Test]
    public void Withdraw_MoreThanBalance_ThrowsInsufficientFundsException()
    {
        var account = new BankAccount(100);
        Assert.Throws<InsufficientFundsException>(() => account.Withdraw(150));
    }

    [Test]
    public void Withdraw_NegativeAmount_ThrowsArgumentException()
    {
        var account = new BankAccount(100);
        Assert.Throws<ArgumentException>(() => account.Withdraw(-10));
    }
}