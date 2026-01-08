using NUnit.Framework;
using UnitTesting.Lab.Project;

namespace UnitTesting.Lab.Tests;

[TestFixture]
public class CalculatorTests
{
    private Calculator _calculator;

    [SetUp]
    public void Setup() => _calculator = new Calculator();

    [TestCase(10, 5, 15)]
    [TestCase(-1, 1, 0)]
    [TestCase(0, 0, 0)]
    public void Add_WhenCalled_ReturnsSum(int a, int b, int expected)
    {
        var result = _calculator.Add(a, b);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(10, 5, 5)]
    [TestCase(5, 10, -5)]
    public void Subtract_WhenCalled_ReturnsDifference(int a, int b, int expected)
    {
        var result = _calculator.Subtract(a, b);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(10, 2, 5)]
    [TestCase(9, 3, 3)]
    public void Divide_ValidInputs_ReturnsQuotient(int a, int b, int expected)
    {
        var result = _calculator.Divide(a, b);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Divide_ByZero_ThrowsException()
    {
        Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));
    }
}