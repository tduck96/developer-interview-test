using System;
using NSubstitute;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services;

public class RebateCalculationServiceTests
{
    private readonly IRebateDataStore _rebateDataStore = Substitute.For<IRebateDataStore>();
    private readonly IProductDataStore _productDataStore = Substitute.For<IProductDataStore>();
    private readonly IRebateCalculator _calculator = Substitute.For<IRebateCalculator>();

    private readonly Rebate _rebate = new() { Identifier = "R1", Incentive = IncentiveType.FixedCashAmount };
    private readonly Product _product = new() { Identifier = "P1" };
    private readonly CalculateRebateRequest _request = new() { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 5m };

    public RebateCalculationServiceTests()
    {
        _rebateDataStore.GetRebate("R1").Returns(_rebate);
        _productDataStore.GetProduct("P1").Returns(_product);

        _calculator.IncentiveType.Returns(IncentiveType.FixedCashAmount);
        _calculator.CanCalculate(_rebate, _product, _request).Returns(true);
        _calculator.Calculate(_rebate, _product, _request).Returns(42m);
    }

    private RebateCalculationService CreateService(params IRebateCalculator[] calculators) =>
        new(_rebateDataStore, _productDataStore, calculators);

    [Fact]
    public void Calculate_ValidRequest_StoresAmountAndReturnsSuccess()
    {
        var result = CreateService(_calculator).Calculate(_request);

        Assert.True(result.Success);
        _rebateDataStore.Received(1).StoreCalculationResult(_rebate, 42m);
    }

    [Fact]
    public void Calculate_RebateNotFound_ReturnsFailureAndStoresNothing()
    {
        _rebateDataStore.GetRebate("R1").Returns((Rebate)null);

        var result = CreateService(_calculator).Calculate(_request);

        Assert.False(result.Success);
        _rebateDataStore.DidNotReceiveWithAnyArgs().StoreCalculationResult(default, default);
    }

    [Fact]
    public void Calculate_ProductNotFound_ReturnsFailureAndStoresNothing()
    {
        _productDataStore.GetProduct("P1").Returns((Product)null);

        var result = CreateService(_calculator).Calculate(_request);

        Assert.False(result.Success);
        _rebateDataStore.DidNotReceiveWithAnyArgs().StoreCalculationResult(default, default);
    }

    [Fact]
    public void Calculate_NoCalculatorForIncentiveType_ReturnsFailureAndStoresNothing()
    {
        var result = CreateService().Calculate(_request);

        Assert.False(result.Success);
        _rebateDataStore.DidNotReceiveWithAnyArgs().StoreCalculationResult(default, default);
    }

    [Fact]
    public void Calculate_CalculatorCannotCalculate_ReturnsFailureAndStoresNothing()
    {
        _calculator.CanCalculate(_rebate, _product, _request).Returns(false);

        var result = CreateService(_calculator).Calculate(_request);

        Assert.False(result.Success);
        _calculator.DidNotReceiveWithAnyArgs().Calculate(default, default, default);
        _rebateDataStore.DidNotReceiveWithAnyArgs().StoreCalculationResult(default, default);
    }

    [Fact]
    public void Constructor_TwoCalculatorsForSameIncentiveType_Throws()
    {
        var duplicate = Substitute.For<IRebateCalculator>();
        duplicate.IncentiveType.Returns(IncentiveType.FixedCashAmount);

        Assert.Throws<ArgumentException>(() => CreateService(_calculator, duplicate));
    }
}
