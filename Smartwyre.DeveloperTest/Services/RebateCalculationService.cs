using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateCalculationService(
    IRebateDataStore rebateDataStore,
    IProductDataStore productDataStore,
    IEnumerable<IRebateCalculator> calculators) : IRebateCalculationService
{
    // Throws on startup if two calculators claim the same incentive type.
    private readonly Dictionary<IncentiveType, IRebateCalculator> _calculators =
        calculators.ToDictionary(c => c.IncentiveType);

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var rebate = rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = productDataStore.GetProduct(request.ProductIdentifier);

        if (rebate is null || product is null)
        {
            return new()
            {
                Success = false
            };
        }

        if (!_calculators.TryGetValue(rebate.Incentive, out var calculator)
            || !calculator.CanCalculate(rebate, product, request))
        {
            return new()
            {
                Success = false
            };
        }

        var rebateAmount = calculator.Calculate(rebate, product, request);
        rebateDataStore.StoreCalculationResult(rebate, rebateAmount);

        return new()
        {
            Success = true
        };
    }
}
