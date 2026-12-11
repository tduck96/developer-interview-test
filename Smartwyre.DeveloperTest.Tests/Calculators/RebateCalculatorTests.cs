using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Calculators;

public class FixedCashAmountCalculatorTests
{
    private readonly FixedCashAmountCalculator _calculator = new();

    private static Rebate Rebate(decimal amount = 100m) =>
        new() { Incentive = IncentiveType.FixedCashAmount, Amount = amount };

    private static Product Product(SupportedIncentiveType supported = SupportedIncentiveType.FixedCashAmount) =>
        new() { SupportedIncentives = supported };

    private static CalculateRebateRequest Request() => new() { Volume = 5m };

    [Fact]
    public void IncentiveType_IsFixedCashAmount() =>
        Assert.Equal(IncentiveType.FixedCashAmount, _calculator.IncentiveType);

    [Fact]
    public void CanCalculate_ValidInputs_ReturnsTrue() =>
        Assert.True(_calculator.CanCalculate(Rebate(), Product(), Request()));

    [Fact]
    public void CanCalculate_ProductDoesNotSupportIncentive_ReturnsFalse() =>
        Assert.False(_calculator.CanCalculate(Rebate(), Product(SupportedIncentiveType.AmountPerUom), Request()));

    [Fact]
    public void CanCalculate_ZeroAmount_ReturnsFalse() =>
        Assert.False(_calculator.CanCalculate(Rebate(amount: 0m), Product(), Request()));

    [Fact]
    public void Calculate_ReturnsRebateAmountRegardlessOfVolume() =>
        Assert.Equal(100m, _calculator.Calculate(Rebate(), Product(), Request()));
}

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

public class AmountPerUomCalculatorTests
{
    private readonly AmountPerUomCalculator _calculator = new();

    private static Rebate Rebate(decimal amount = 2m) =>
        new() { Incentive = IncentiveType.AmountPerUom, Amount = amount };

    private static Product Product(SupportedIncentiveType supported = SupportedIncentiveType.AmountPerUom) =>
        new() { SupportedIncentives = supported };

    private static CalculateRebateRequest Request(decimal volume = 5m) => new() { Volume = volume };

    [Fact]
    public void IncentiveType_IsAmountPerUom() =>
        Assert.Equal(IncentiveType.AmountPerUom, _calculator.IncentiveType);

    [Fact]
    public void CanCalculate_ValidInputs_ReturnsTrue() =>
        Assert.True(_calculator.CanCalculate(Rebate(), Product(), Request()));

    [Fact]
    public void CanCalculate_ProductDoesNotSupportIncentive_ReturnsFalse() =>
        Assert.False(_calculator.CanCalculate(Rebate(), Product(SupportedIncentiveType.FixedRateRebate), Request()));

    [Theory]
    [InlineData(0, 5)]
    [InlineData(2, 0)]
    public void CanCalculate_AnyRequiredValueZero_ReturnsFalse(decimal amount, decimal volume) =>
        Assert.False(_calculator.CanCalculate(Rebate(amount), Product(), Request(volume)));

    [Fact]
    public void Calculate_ReturnsAmountTimesVolume() =>
        Assert.Equal(10m, _calculator.Calculate(Rebate(2m), Product(), Request(5m)));
}
