using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

/// <summary>
/// Reads rebates and persists rebate calculation results.
/// </summary>
public interface IRebateDataStore
{
    /// <summary>
    /// Gets the rebate with the given identifier, or null if it does not exist.
    /// </summary>
    Rebate GetRebate(string rebateIdentifier);

    /// <summary>
    /// Stores the calculated rebate amount against the given rebate.
    /// </summary>
    void StoreCalculationResult(Rebate account, decimal rebateAmount);
}
