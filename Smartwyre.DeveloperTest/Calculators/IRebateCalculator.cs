using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Calculators;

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
