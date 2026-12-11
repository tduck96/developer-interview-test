using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Calculators;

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
