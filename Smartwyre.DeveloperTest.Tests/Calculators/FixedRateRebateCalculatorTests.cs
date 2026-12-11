using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Calculators;

public class FixedRateRebateCalculatorTests
{
    private readonly FixedRateRebateCalculator _calculator = new();

    private static Rebate Rebate(decimal percentage = 0.1m) =>
        new() { Incentive = IncentiveType.FixedRateRebate, Percentage = percentage };

    private static Product Product(decimal price = 10m, SupportedIncentiveType supported = SupportedIncentiveType.FixedRateRebate) =>
        new() { Price = price, SupportedIncentives = supported };

    private static CalculateRebateRequest Request(decimal volume = 5m) => new() { Volume = volume };

    [Fact]
    public void IncentiveType_IsFixedRateRebate() =>
        Assert.Equal(IncentiveType.FixedRateRebate, _calculator.IncentiveType);

    [Fact]
    public void CanCalculate_ValidInputs_ReturnsTrue() =>
        Assert.True(_calculator.CanCalculate(Rebate(), Product(), Request()));

    [Fact]
    public void CanCalculate_ProductDoesNotSupportIncentive_ReturnsFalse() =>
        Assert.False(_calculator.CanCalculate(Rebate(), Product(supported: SupportedIncentiveType.FixedCashAmount), Request()));

    [Theory]
    [InlineData(0, 10, 5)]
    [InlineData(0.1, 0, 5)]
    [InlineData(0.1, 10, 0)]
    public void CanCalculate_AnyRequiredValueZero_ReturnsFalse(decimal percentage, decimal price, decimal volume) =>
        Assert.False(_calculator.CanCalculate(Rebate(percentage), Product(price), Request(volume)));

    [Fact]
    public void Calculate_ReturnsPriceTimesPercentageTimesVolume() =>
        Assert.Equal(5m, _calculator.Calculate(Rebate(0.1m), Product(10m), Request(5m)));
}
