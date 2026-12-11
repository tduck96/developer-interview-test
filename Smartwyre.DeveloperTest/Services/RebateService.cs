// I'd rename this to RebateCalculationService as it seems more accurate to what the service is doing, but I've kept the original name.
// Rebate service to me reads more like a CRUD service for rebates, whereas this is more of a calculation service for rebates
// Perhaps nitpicky, but I think it makes the purpose of the service clearer.
using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService(
    IRebateDataStore rebateDataStore,
    IProductDataStore productDataStore,
    IEnumerable<IRebateCalculator> calculators) : IRebateService
{
    // Throws on startup if two calculators claim the same incentive type.
    private readonly Dictionary<IncentiveType, IRebateCalculator> _calculators =
        calculators.ToDictionary(c => c.IncentiveType);

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        // In real life these would probably be async calls to a database, but for the purposes of this test we can assume they are synchronous.
        // I'd expect we'd also have some sort of IsSuccess check here and fail fast if we recieve 404s or 500s from the database, but for the purposes of this test we can assume that the data store will always return a valid response.
        var rebate = rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = productDataStore.GetProduct(request.ProductIdentifier);

        // Fail fast, eliminate bloat from other pieces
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
                // In this backwards compatibility scenario, we have incentive type that we don't support, we'd likely want return message from service, but for simplicity sake, we can just return a simple success/failure result.
            };
        }

        var rebateAmount = calculator.Calculate(rebate, product, request);

        // Same as above on the saves 
        rebateDataStore.StoreCalculationResult(rebate, rebateAmount);

        return new()
        {
            Success = true
        };
    }
}
