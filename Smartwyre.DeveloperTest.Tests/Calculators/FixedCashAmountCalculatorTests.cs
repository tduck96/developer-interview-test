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
