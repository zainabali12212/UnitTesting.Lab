using NUnit.Framework;
using Moq;
using UnitTesting.Lab.Project;

namespace UnitTesting.Lab.Tests;

[TestFixture]
public class WeatherReporterTests
{
    private Mock<IWeatherService> _mockService;
    private WeatherReporter _reporter;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<IWeatherService>();
        _reporter = new WeatherReporter(_mockService.Object);
    }

    [Test]
    public void GetReport_WhenFreezing_ReturnsFreezingMessage()
    {
        _mockService.Setup(s => s.GetTemperature("Oslo")).Returns(-5);
        _mockService.Setup(s => s.GetWindConditions("Oslo")).Returns("Strong Wind");

        var report = _reporter.GetReport("Oslo");

        Assert.That(report, Does.Contain("Brrr! It's freezing"));
        Assert.That(report, Does.Contain("Strong Wind"));
        _mockService.Verify(s => s.LogRequest("Oslo"), Times.Once);
    }

    [Test]
    public void GetReport_WhenCool_ReturnsCoolMessage()
    {
        _mockService.Setup(s => s.GetTemperature("London")).Returns(15);
        _mockService.Setup(s => s.GetWindConditions("London")).Returns("Light Rain");

        var report = _reporter.GetReport("London");

        Assert.That(report, Does.Contain("It's cool"));
        Assert.That(report, Does.Contain("Light Rain"));
    }

    [Test]
    public void GetReport_WhenWarm_ReturnsWarmMessage()
    {
        _mockService.Setup(s => s.GetTemperature("Dubai")).Returns(35);
        _mockService.Setup(s => s.GetWindConditions("Dubai")).Returns("Sunny");

        var report = _reporter.GetReport("Dubai");

        Assert.That(report, Does.Contain("It's warm"));
        Assert.That(report, Does.Contain("Sunny"));
    }

    [Test]
    public void GetReport_WhenServiceThrowsException_ReturnsErrorMessage()
    {
        _mockService.Setup(s => s.GetTemperature(It.IsAny<string>())).Throws<WeatherServiceException>();

        var report = _reporter.GetReport("Unknown");

        Assert.That(report, Does.Contain("Unable to get weather report"));
    }
}