using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Calculators;

// All in one file so you can review easily, not to mimic prod standards

/// <summary>
/// Validates and calculates the rebate amount for a single incentive type.
/// Add a new implementation (and register it) to support a new incentive type.
/// </summary>
public interface IRebateCalculator
{
    /// <summary>
    /// The incentive type this calculator handles. Used as the lookup key.
    /// </summary>
    IncentiveType IncentiveType { get; }

    /// <summary>
    /// True when the rebate, product and request are valid for this incentive type.
    /// </summary>
    bool CanCalculate(Rebate rebate, Product product, CalculateRebateRequest request);

    /// <summary>
    /// The rebate amount. Only call after <see cref="CanCalculate"/> returns true.
    /// </summary>
    decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request);
}

public class FixedCashAmountCalculator : IRebateCalculator
{
    public IncentiveType IncentiveType => IncentiveType.FixedCashAmount;

    public bool CanCalculate(Rebate rebate, Product product, CalculateRebateRequest request) =>
        product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount)
        && rebate.Amount != 0;

    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request) =>
        rebate.Amount;
}

public class FixedRateRebateCalculator : IRebateCalculator
{
    public IncentiveType IncentiveType => IncentiveType.FixedRateRebate;

    public bool CanCalculate(Rebate rebate, Product product, CalculateRebateRequest request) =>
        product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate)
        && rebate.Percentage != 0
        && product.Price != 0
        && request.Volume != 0;

    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request) =>
        product.Price * rebate.Percentage * request.Volume;
}

public class AmountPerUomCalculator : IRebateCalculator
{
    public IncentiveType IncentiveType => IncentiveType.AmountPerUom;

    public bool CanCalculate(Rebate rebate, Product product, CalculateRebateRequest request) =>
        product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom)
        && rebate.Amount != 0
        && request.Volume != 0;

    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request) =>
        rebate.Amount * request.Volume;
}
