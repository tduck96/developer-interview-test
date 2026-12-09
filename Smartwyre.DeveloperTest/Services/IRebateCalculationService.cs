using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

/// <summary>
/// Runs the "calculate a rebate" use case.
/// </summary>
public interface IRebateCalculationService
{
    /// <summary>
    /// Loads the rebate and product for the request, calculates the rebate amount
    /// for the rebate's incentive type and stores the result when successful.
    /// </summary>
    /// <param name="request">The rebate and product identifiers and the volume to calculate for.</param>
    /// <returns>A result whose <c>Success</c> is false when the rebate or product is not found or the request is not valid for the incentive type.</returns>
    CalculateRebateResult Calculate(CalculateRebateRequest request);
}
